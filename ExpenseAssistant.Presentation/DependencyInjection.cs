using System.Reflection;

namespace ExpenseAssistant.Presentation
{
	public static class DependencyInjection
	{
		public static void AddConfig(this IServiceCollection services, IConfiguration configuration)
		{
			// Bind options from appsettings
			services.Configure<ConnectionStringOptions>(configuration.GetSection(ConnectionStringOptions.SectionName));
			services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
			services.Configure<SpeedSMSOptions>(configuration.GetSection(SpeedSMSOptions.SectionName));
			services.Configure<GeminiOptions>(configuration.GetSection(GeminiOptions.SectionName));
			services.Configure<WhisperOptions>(configuration.GetSection(WhisperOptions.SectionName));
			services.Configure<RSAOptions>(configuration.GetSection(RSAOptions.SectionName));
			services.Configure<SePayOptions>(configuration.GetSection(SePayOptions.SectionName));
            services.Configure<AiModuleOptions>(configuration.GetSection(AiModuleOptions.SectionName));
			services.Configure<CloudinaryOptions>(configuration.GetSection(CloudinaryOptions.SectionName));
			services.Configure<PayOSOptions>(configuration.GetSection(PayOSOptions.SectionName));
			services.Configure<MomoOptions>(configuration.GetSection(MomoOptions.SectionName));
			services.Configure<PaymentReturnOptions>(configuration.GetSection(PaymentReturnOptions.SectionName));
			services.Configure<OAuthOptions>(configuration.GetSection(OAuthOptions.SectionName));
			services.Configure<SendGridOptions>(configuration.GetSection(SendGridOptions.SectionName));
			services.Configure<GmailOptions>(configuration.GetSection(GmailOptions.SectionName));



            services.AddApplicationDI()
		   .AddInfrastructureDI();

			//services.AddScoped<INotificationSender, NotificationSender>();
			services.AddSwaggerUIAuthentication();
			services.ConfigureIdentity();
			services.AddAuthenticationBearer(configuration);
			services.AddCors();
			services.AddSwaggerExamplesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
		}

		public static void ConfigureIdentity(this IServiceCollection services)
		{
			services.AddIdentity<User, IdentityRole<Guid>>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 8;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.User.AllowedUserNameCharacters =
				"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
				options.User.RequireUniqueEmail = true;

				//Config SingIn
				options.SignIn.RequireConfirmedPhoneNumber = false;
				options.SignIn.RequireConfirmedEmail = true;

			})
			.AddEntityFrameworkStores<DatabaseContext>()
			.AddDefaultTokenProviders();
		}

		public static void AddSwaggerUIAuthentication(this IServiceCollection services)
		{
			services.AddSwaggerGen(c =>
			{
                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Expense Assistant API", Version = "v1", Description = "**[Open Custom Swagger Documentation](/docs/index.html)**" });

				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Description = "JWT Authorization header using the Bearer scheme.",
					Type = SecuritySchemeType.Http,
					Scheme = "bearer",
					BearerFormat = "JWT",
					Name = "Authorization",
					In = ParameterLocation.Header
				});

				c.AddSecurityRequirement(new OpenApiSecurityRequirement
				{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer"
							}
						},
						new string[]{}
					}
				});

				c.ExampleFilters();

			});
		}

		public static void AddAuthenticationBearer(this IServiceCollection services, IConfiguration configuration)
		{
			var isProduction = configuration.GetValue<bool>("IsProduction", false);

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.SaveToken = true;
				options.RequireHttpsMetadata = false;
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ClockSkew = TimeSpan.Zero,

					ValidAudience = configuration["JWT:ValidAudience"],
					ValidIssuer = configuration["JWT:ValidIssuer"],
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]))

				};

				options.Events = new JwtBearerEvents
				{
					OnMessageReceived = context =>
					{
						var path = context.HttpContext.Request.Path;
						if ((path.StartsWithSegments("/notificationHub") || path.StartsWithSegments("/chatHub")) &&
							context.Request.Query.TryGetValue("access_token", out var accessToken))
						{
							context.Token = accessToken.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
						}
						return Task.CompletedTask;
					},

					OnAuthenticationFailed = context =>
					{
						context.Response.StatusCode = StatusCodes.Status401Unauthorized;
						return Task.CompletedTask;
					},

					OnChallenge = async context =>
					{
						context.HandleResponse();

						context.Response.StatusCode = StatusCodes.Status401Unauthorized;
						context.Response.ContentType = "application/json";

						var errorMessage = ErrorMessages.ErrorMessageUnauthorized;
						await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = errorMessage }));
					},

					OnForbidden = async context =>
					{
						context.Response.StatusCode = StatusCodes.Status403Forbidden;
						context.Response.ContentType = "application/json";

						var errorMessage = ErrorMessages.ErrorMessageNoPermission;
						await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = errorMessage }));
					}
				};
			})
			.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
			{
				// Cấu hình cookie cho OAuth trên production
				options.Cookie.HttpOnly = true;
				options.Cookie.IsEssential = true;
				
				if (isProduction)
				{
					options.Cookie.SameSite = SameSiteMode.None;
					options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
				}
				else
				{
					options.Cookie.SameSite = SameSiteMode.Lax;
					options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
				}
			})
			.AddGoogle("Google", googleOptions =>
			{
				googleOptions.ClientId = configuration["Google:ClientId"];
				googleOptions.ClientSecret = configuration["Google:ClientSecret"];
				googleOptions.CallbackPath = "/signin-google";
				googleOptions.Scope.Add("profile");
				googleOptions.Scope.Add("email");
				googleOptions.SaveTokens = true;
				googleOptions.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "sub");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
				googleOptions.ClaimActions.MapJsonKey("picture", "picture");
				
				// Cấu hình Correlation Cookie cho OAuth flow
				googleOptions.CorrelationCookie.HttpOnly = true;
				googleOptions.CorrelationCookie.IsEssential = true;
				
				if (isProduction)
				{
					googleOptions.CorrelationCookie.SameSite = SameSiteMode.None;
					googleOptions.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
				}
				else
				{
					googleOptions.CorrelationCookie.SameSite = SameSiteMode.Lax;
					googleOptions.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
				}
			})
			.AddFacebook("Facebook", opt =>
			{
				opt.ClientId = configuration["Facebook:AppId"];
				opt.ClientSecret = configuration["Facebook:AppSecret"];

				opt.Fields.Add("picture");
				opt.Scope.Add("email");
				opt.Scope.Add("public_profile");

				opt.ClaimActions.MapCustomJson("picture", user =>
				{
					return user.TryGetProperty("picture", out var pictureProp) &&
						   pictureProp.TryGetProperty("data", out var dataProp) &&
						   dataProp.TryGetProperty("url", out var urlProp)
						? urlProp.GetString()
						: null;
				});
				
				// Cấu hình Correlation Cookie cho OAuth flow
				opt.CorrelationCookie.HttpOnly = true;
				opt.CorrelationCookie.IsEssential = true;
				
				if (isProduction)
				{
					opt.CorrelationCookie.SameSite = SameSiteMode.None;
					opt.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
				}
				else
				{
					opt.CorrelationCookie.SameSite = SameSiteMode.Lax;
					opt.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
				}
			});
		}
		public static void AddCors(this IServiceCollection services)
		{
			services.AddCors(options =>
			{
				options.AddPolicy("AllowSpecificOrigins", policy =>
				{
					policy.WithOrigins("http://localhost:5173", "https://vinance-delta.vercel.app")
						  .AllowAnyMethod()
						  .AllowAnyHeader()
						  .AllowCredentials();
				});
			});
		}
	}
}
