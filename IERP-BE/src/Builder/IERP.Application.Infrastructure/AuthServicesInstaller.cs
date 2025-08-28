using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace IERP.Application.Infrastructure
{
    public class AuthServicesInstaller
    {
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