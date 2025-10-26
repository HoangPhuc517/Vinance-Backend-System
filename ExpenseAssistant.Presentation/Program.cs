
using DotNetEnv;
using ExpenseAssistant.Infrastructure.Serialization;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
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

builder.Services.AddHttpClient();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Configure session for state parameter security
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddConfig(builder.Configuration);

builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
});

//FirebaseApp.Create(new AppOptions()
//{
//    Credential = GoogleCredential.FromFile("firebase-adminsdk.json")
//});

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


app.UseDefaultFiles();
app.UseStaticFiles();

//Sẽ mở lại khi deploy
//if (app.Environment.IsProduction())
//{
//	app.UseHttpsRedirection();
//}

app.UseMiddleware<ResponseWrapperMiddleware>();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
