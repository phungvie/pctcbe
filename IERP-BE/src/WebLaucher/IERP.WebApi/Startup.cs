using FluentValidation.AspNetCore;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using IERP.Application.Infrastructure;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Application.Services.Hubs;
using IERP.Application.Services.Implementations;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.Extensions.JsonConverters;
using IERP.Services.Implementations.Internal;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;

    namespace IERP.Web
    {
        public class Startup
        {
            public IConfiguration Configuration { get; }

            public IWebHostEnvironment Environment { get; }

            public Startup(IWebHostEnvironment environment, IConfiguration configuration)
            {
                Environment = environment;
                Configuration = configuration;
            }

            public void ConfigureServices(IServiceCollection services)
            {
                CoreServicesInstaller.ConfigureCoreServices(services, Configuration);
                AuthServicesInstaller.ConfigureServicesAuth(services, Configuration);
                ApplicationServicesInstaller.ConfigureApplicationServices(services, Configuration);

                services.RegisterCoreInfrastructure(Configuration);
                services.AddDatabaseDeveloperPageExceptionFilter();

			//services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			//.AddJwtBearer(options =>
			//{
			//    options.Authority = Configuration["Keycloak:Authority"];
			//    options.Audience = Configuration["Keycloak:ClientId"];
			//    options.RequireHttpsMetadata =
			//        Convert.ToBoolean(Configuration["Keycloak:RequireHttpsMetadata"]);
			//});

			//services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			//             .AddJwtBearer(options =>
			//             {
			//              options.Authority = $"{Configuration["Keycloak:BaseUrl"]}/realms/{Configuration["Keycloak:Realm"]}";
			//              options.RequireHttpsMetadata = false;
			//              options.TokenValidationParameters = new TokenValidationParameters
			//              {
			//               ValidateAudience = true,
			//               ValidAudience = Configuration["Keycloak:ClientId"],
			//               ValidateIssuer = true,
			//               ValidIssuer = $"{Configuration["Keycloak:BaseUrl"]}/realms/{Configuration["Keycloak:Realm"]}"
			//              };
			//             });
			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	            .AddJwtBearer(options =>
	            {
		            options.Authority = Configuration["KeycloakAuth:Authority"];
		            options.RequireHttpsMetadata = false;

		            options.TokenValidationParameters = new TokenValidationParameters
		            {
			            ValidateAudience = true,
			            ValidAudience = Configuration["KeycloakAuth:Audience"],
			            ValidateIssuer = true,
			            ValidIssuer = Configuration["KeycloakAuth:Authority"]
		            };
	            });

			// HttpClient để gọi Keycloak xin token
			services.AddHttpClient<IKeycloakAuthService, KeycloakAuthService>();

                services.AddAuthorization(options =>
                {
                    options.DefaultPolicy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
                });

                ServiceLocator.SetLocatorProvider(services.BuildServiceProvider);
                services.AddMvc(option => option.EnableEndpointRouting = false);
                services.AddControllers()
                        .AddJsonOptions(options =>
                        {
                            options.JsonSerializerOptions.Converters.Add(new AntiXssJsonConverter());
                        });
                services.AddFluentValidationAutoValidation();
                services.AddHttpClient<ICaptchaValidator, GoogleReCaptchaValidator>();
                services.AddSignalR(options => { options.EnableDetailedErrors = true; });
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IERP Api", Version = "v1" });
                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                          Enter 'Bearer' [space] and then your token in the text input below.
                          \r\n\r\nExample: 'Bearer 12345abcdef'",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer"
                    });
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                            Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                },
                                Scheme = "oauth2",
                                Name = "Bearer",
                                In = ParameterLocation.Header,

                            },
                            new List<string>()
                        }
                    });
                    // Set the comments path for the Swagger JSON and UI.
                    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    c.IncludeXmlComments(xmlPath);
                });
                services.AddDbContext<AuthDbContext>(options =>
                    options.UseSqlServer(Configuration.GetConnectionString("AuthConnection")));

                services.AddDbContext<CoreDbContext>(options =>
                    options.UseSqlServer(Configuration.GetConnectionString("CoreConnection")));

                services.AddDbContext<ExternalDbContext>(options =>
                    options.UseSqlServer(Configuration.GetConnectionString("ExternalConnection")));
                services.AddHangfire(x =>
                {
                    x.UseSqlServerStorage(Configuration.GetConnectionString("HangfireLog"));
                });
                services.AddHangfireServer();
            }

            public void Configure(IApplicationBuilder app)
            {
                if (Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                app.UseStaticFiles();
                app.UseAuthentication();
                app.UseRouting();
                app.UseCommonCors();
                app.UseAuthorization();
                app.UseCustomMiddleware();
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                    endpoints.MapControllers();
                    endpoints.MapHub<NotificationHub>("/hubs/notify");
                });
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "IERP API V1");
                });
                if (Configuration.GetValue<bool>("HangfireOptions:EnableCredential"))
                {
                    app.UseHangfireDashboard(Configuration.GetValue<string>("HangfireOptions:DashboardUrl"), new DashboardOptions()
                    {
                        DashboardTitle = "Hangfire Dashboard",
                        Authorization = new[] {
                            new HangfireCustomBasicAuthenticationFilter{
                                User = Configuration.GetSection("HangfireOptions:UserName").Value,
                                Pass = Configuration.GetSection("HangfireOptions:Password").Value
                            }
                        }
                    });
                }
                else
                    app.UseHangfireDashboard(Configuration.GetValue<string>("HangfireOptions:DashboardUrl"));
            }
        }
    }
