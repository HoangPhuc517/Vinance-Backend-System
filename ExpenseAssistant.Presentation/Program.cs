using Coravel;
using DotNetEnv;
using ExpenseAssistant.Infrastructure.Background.Jobs;
using ExpenseAssistant.Infrastructure.Serialization;
using ExpenseAssistant.Presentation.Hangfire;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System.Globalization;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Load biến môi trường từ .env
Env.Load();

// Add services to the container.
builder.Services.AddControllers()
                .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                        options.JsonSerializerOptions.Converters.Add(new DateTimeOffsetJsonConverter());
                    });

ExcelPackage.License.SetNonCommercialPersonal("Vinance");

builder.Services.AddHttpClient();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Configure Data Protection for Azure (để persist cookies khi app restart)
var dataProtectionPath = Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys");
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath))
    .SetApplicationName("ExpenseAssistant");

// Configure session for state parameter security
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    
    // Trên production (HTTPS), cần SameSite=None để OAuth redirect hoạt động
    if (builder.Environment.IsProduction())
    {
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }
    else
    {
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    }
});

builder.Services.AddConfig(builder.Configuration);
builder.Services.AddHangfireServer();

builder.Services.AddSwaggerGen();

string credentialJson = builder.Configuration.GetValue<string>("FirebaseAdminCredentials");

//if (!string.IsNullOrEmpty(credentialJson))
//{
//    try
//    {
//        GoogleCredential credential = GoogleCredential.FromJson(credentialJson);

//        if (FirebaseApp.DefaultInstance == null)
//        {
//            FirebaseApp.Create(new AppOptions()
//            {
//                Credential = credential
//            });
//            Console.WriteLine("Firebase App initialized successfully from Environment Variable.");
//        }
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"FATAL: Failed to initialize Firebase from JSON. Error: {ex.Message}");
//    }
//}
//else
//{
//    Console.WriteLine("WARNING: Firebase not initialized. Credential variable is missing.");
//}

// Initialize Firebase from a file (for local development)
var credential = GoogleCredential.FromFile("firebase-adminsdk.json");

FirebaseApp.Create(new AppOptions
{
    Credential = credential
});

var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.DisplayRequestDuration();
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<DatabaseContext>();
        context.Database.Migrate();
        SeedDataHelper.SeedAllEntities(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Services.UseScheduler(scheduler =>
{
    scheduler
        .Schedule<CheckBudgetTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckBudgetTimeJob));

    scheduler
        .Schedule<CheckAdvertiseTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckAdvertiseTimeJob));

    scheduler
        .Schedule<CheckEventTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckEventTimeJob));

    scheduler
        .Schedule<CheckPeriodicTransactionJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckPeriodicTransactionJob));

    scheduler
        .Schedule<CheckUserLastAccessTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckUserLastAccessTimeJob));

    scheduler
        .Schedule<CheckSavingGoalTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckSavingGoalTimeJob));

    scheduler
        .Schedule<CheckMembershipTimeJob>()
        .EveryMinute()
        .PreventOverlapping(nameof(CheckMembershipTimeJob)); 
    
    scheduler
        .Schedule<CheckDebtTimeJob>()
        .Hourly()
        .PreventOverlapping(nameof(CheckDebtTimeJob));
})
.LogScheduledTaskProgress();


app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("AllowSpecificOrigins");


if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

app.UseMiddleware<MaintenanceMiddleware>();

app.MapControllers();

app.Run();
