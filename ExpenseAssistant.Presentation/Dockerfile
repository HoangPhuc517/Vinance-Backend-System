#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
ENV ASPNETCORE_URLS=http://+:8080;https://+:8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ExpenseAssistant.Presentation/ExpenseAssistant.Presentation.csproj", "ExpenseAssistant.Presentation/"]
COPY ["ExpenseAssistant.Application/ExpenseAssistant.Application.csproj", "ExpenseAssistant.Application/"]
COPY ["ExpenseAssistant.Domain/ExpenseAssistant.Domain.csproj", "ExpenseAssistant.Domain/"]
COPY ["ExpenseAssistant.Infrastructure/ExpenseAssistant.Infrastructure.csproj", "ExpenseAssistant.Infrastructure/"]

RUN dotnet restore "./ExpenseAssistant.Presentation/ExpenseAssistant.Presentation.csproj"
COPY . .
WORKDIR "/src/ExpenseAssistant.Presentation"
RUN dotnet build "./ExpenseAssistant.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ExpenseAssistant.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

USER root
RUN apt-get update && apt-get install -y openssl && rm -rf /var/lib/apt/lists/* && \
    mkdir -p /https && \
    openssl req -x509 -newkey rsa:4096 -keyout /https/aspnetcore.key -out /https/aspnetcore.crt -days 365 -nodes -subj "/C=US/ST=State/L=City/O=Organization/CN=localhost" && \
    openssl pkcs12 -export -out /https/aspnetcore.pfx -inkey /https/aspnetcore.key -in /https/aspnetcore.crt -passout pass:password && \
    chown -R app:app /https
USER app

ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/aspnetcore.pfx
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=password
ENTRYPOINT ["dotnet", "ExpenseAssistant.Presentation.dll"]