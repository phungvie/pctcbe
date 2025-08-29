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
		//public static void ConfigureServicesAuth(IServiceCollection services, IConfiguration configuration)
		//{
		//    var jwtAppSettingOptions = configuration.GetSection(nameof(JwtIssuerOptions));
		//    var secretKey = jwtAppSettingOptions[nameof(JwtIssuerOptions.JwtKey)];
		//    SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey));

		//    var tokenValidationParameters = new TokenValidationParameters
		//    {
		//        ValidateAudience = false,
		//        ValidateIssuer = false,
		//        ValidateActor = false,
		//        ValidateLifetime = true,

		//        ValidIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)],
		//        ValidAudience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)],

		//        ValidateIssuerSigningKey = true,
		//        IssuerSigningKey = signingKey,
		//        RequireExpirationTime = false,
		//        ClockSkew = TimeSpan.Zero,
		//    };

		//    services.Configure<JwtIssuerOptions>(options =>
		//    {
		//        options.Issuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
		//        options.Audience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)];
		//        options.ExpirationInMinutes = jwtAppSettingOptions[nameof(JwtIssuerOptions.ExpirationInMinutes)].ParseInt();
		//        options.JwtKey = secretKey;
		//        options.SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
		//        options.TokenValidationParameters = tokenValidationParameters;
		//    });

		//    services
		//        .AddAuthentication(options =>
		//        {
		//            // Mặc định dùng hệ thống cũ (JwtCore)
		//            options.DefaultScheme = "JwtCore";
		//            options.DefaultAuthenticateScheme = "JwtCore";
		//            options.DefaultChallengeScheme = "JwtCore";
		//        })
		//        // Hệ thống cũ
		//        .AddJwtBearer("JwtCore", options =>
		//        {
		//            options.ClaimsIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
		//            options.TokenValidationParameters = tokenValidationParameters;
		//            options.SaveToken = true;
		//            options.Events = new JwtBearerEvents
		//            {
		//                OnMessageReceived = context =>
		//                {
		//                    var accessToken = context.Request.Query["access_token"];
		//                    if (!string.IsNullOrEmpty(accessToken))
		//                    {
		//                        context.Token = accessToken;
		//                    }
		//                    return Task.CompletedTask;
		//                },
		//                OnAuthenticationFailed = context =>
		//                {
		//                    var te = context.Exception;
		//                    return Task.CompletedTask;
		//                }
		//            };
		//        })
		//        // Keycloak
		//        .AddJwtBearer("Keycloak", options =>
		//        {
		//            options.Authority = configuration["Keycloak:Authority"];
		//            options.Audience = configuration["Keycloak:ClientId"];
		//            options.RequireHttpsMetadata = false;

		//            options.Events = new JwtBearerEvents
		//            {
		//                OnMessageReceived = context =>
		//                {
		//                    var accessToken = context.Request.Query["access_token"];
		//                    if (!string.IsNullOrEmpty(accessToken))
		//                    {
		//                        context.Token = accessToken;
		//                    }
		//                    return Task.CompletedTask;
		//                }
		//            };
		//        });

		//    services.AddAuthorization();
		//}
		public static void ConfigureServicesAuth(IServiceCollection services, IConfiguration configuration)
		{
			// Cấu hình Authentication để sử dụng Keycloak làm phương thức duy nhất và mặc định
			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
				.AddJwtBearer(options => // Mặc định scheme là "Bearer"
				{
					options.Authority = configuration["Keycloak:Authority"];
					options.Audience = configuration["Keycloak:Audience"];
					options.RequireHttpsMetadata =
						configuration.GetValue<bool>("Keycloak:RequireHttpsMetadata");

					var handler = new HttpClientHandler();
					handler.UseProxy = false;
					handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
					options.BackchannelHttpHandler = handler;

					// Giữ lại phần xử lý token từ query string nếu bạn cần
					// cho các kết nối như SignalR
					options.Events = new JwtBearerEvents
					{
						OnMessageReceived = context =>
						{
							var accessToken = context.Request.Query["access_token"];
							if (!string.IsNullOrEmpty(accessToken))
							{
								context.Token = accessToken;
							}
							return Task.CompletedTask;
						}
					};
				});

			// Cấu hình Authorization (phân quyền)
			services.AddAuthorization(options =>
			{
				// Bạn có thể thêm các policy phân quyền dựa trên role của Keycloak tại đây
				// Ví dụ:
				// options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
			});
		}
	}
}
