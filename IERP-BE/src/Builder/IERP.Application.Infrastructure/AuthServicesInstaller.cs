using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Security;

namespace IERP.Application.Infrastructure
{
    public class AuthServicesInstaller
    {
        public static void ConfigureServicesAuth(IServiceCollection services, IConfiguration configuration)
        {
            var jwtAppSettingOptions = configuration.GetSection(nameof(JwtIssuerOptions));
            var secretKey = jwtAppSettingOptions[nameof(JwtIssuerOptions.JwtKey)];
            SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey));
            // Configure JwtIssuerOptions

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateActor = false,
                ValidateLifetime = true,
                //ValidateIssuer = true,
                ValidIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)],

                //ValidateAudience = true,
                ValidAudience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)],

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                RequireExpirationTime = false,
                //ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
            };

            services.Configure<JwtIssuerOptions>(
                options =>
                {
                    options.Issuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
                    options.Audience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)];
                    options.ExpirationInMinutes = jwtAppSettingOptions[nameof(JwtIssuerOptions.ExpirationInMinutes)].ParseInt();
                    options.JwtKey = secretKey;
                    options.SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
                    options.TokenValidationParameters = tokenValidationParameters;
                });

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.ClaimsIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
                    options.TokenValidationParameters = tokenValidationParameters;
                    options.SaveToken = true;
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            if (string.IsNullOrEmpty(accessToken) == false)
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = context =>
                        {
                            var te = context.Exception;
                            return Task.CompletedTask;
                        }
                    };
                });
        }
    }
}

//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//namespace IERP.Application.Infrastructure
//{
//    public static class AuthenticationInstaller
//    {
//        public static IServiceCollection AddCustomAuthentication(this IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddAuthentication(options =>
//            {
//                // Mặc định là JwtCustom
//                options.DefaultScheme = "JwtCustom";
//            })
//            .AddJwtBearer("JwtCustom", options =>
//            {
//                // JWT mặc định của hệ thống cũ
//                options.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuer = true,
//                    ValidateAudience = true,
//                    ValidateLifetime = true,
//                    ValidateIssuerSigningKey = true,
//                    ValidIssuer = configuration["Jwt:Issuer"],       // appsettings.json
//                    ValidAudience = configuration["Jwt:Audience"],   // appsettings.json
//                    IssuerSigningKey = new SymmetricSecurityKey(
//                        Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]))
//                };
//            })
//            .AddJwtBearer("Keycloak", options =>
//            {
//                // Keycloak
//                options.Authority = configuration["Keycloak:Authority"]; // ví dụ: https://keycloak.mydomain.com/realms/myrealm
//                options.Audience = configuration["Keycloak:ClientId"];   // ClientId trong Keycloak
//                options.RequireHttpsMetadata = false;
//            });

//            return services;
//        }
//    }
//}




