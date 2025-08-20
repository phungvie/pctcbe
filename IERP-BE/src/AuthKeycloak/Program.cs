//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();















using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Đọc cấu hình từ appsettings.json
var keycloakConfig = builder.Configuration.GetSection("Keycloak");

// Thêm dịch vụ Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = keycloakConfig["Authority"];
        options.Audience = keycloakConfig["Audience"];
        // Vì Keycloak của bạn đang chạy trên HTTP ở môi trường dev, cần set giá trị này là false
        options.RequireHttpsMetadata = false;

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                // Ghi log lỗi xác thực nếu cần
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            }
        };
    });

// Thêm dịch vụ Authorization
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Quan trọng: Thêm 2 dòng middleware này
// UseAuthentication phải được gọi trước UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();














//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authentication.OpenIdConnect;
//using Microsoft.IdentityModel.Protocols.OpenIdConnect;

//var builder = WebApplication.CreateBuilder(args);

//// 1. Thêm dịch vụ xác thực vào DI Container
//builder.Services.AddAuthentication(options =>
//{
//    // Sử dụng Cookie để lưu session đăng nhập ở phía client (trình duyệt)
//    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;

//    // Sử dụng OIDC để thực hiện quá trình đăng nhập với Keycloak
//    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
//})
//.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
//.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
//{
//    // URL của Keycloak realm
//    options.Authority = "http://localhost:8080/realms/portal-realm";

//    // Tên client đã tạo trong Keycloak
//    options.ClientId = "portal-api";

//    // Secret của client đã lấy ở bước trên
//    options.ClientSecret = "NSZSphnP2maMBufiNYNJPkPDtmJjIL2G"; // <== THAY THẾ BẰNG SECRET CỦA BẠN

//    // Loại phản hồi mong muốn. 'code' là cho Authorization Code Flow.
//    options.ResponseType = OpenIdConnectResponseType.Code;

//    // Lưu các token nhận được từ Keycloak
//    options.SaveTokens = true;

//    // Yêu cầu các thông tin cơ bản của user
//    options.Scope.Clear();
//    options.Scope.Add("openid");
//    options.Scope.Add("profile");
//    options.Scope.Add("email");

//    // Tắt kiểm tra HTTPS cho môi trường dev (vì Keycloak chạy trên HTTP)
//    options.RequireHttpsMetadata = false;
//});


//// Thêm dịch vụ Razor Pages
//builder.Services.AddRazorPages()
//    .AddRazorPagesOptions(options =>
//    {
//        // Yêu cầu xác thực để truy cập trang Privacy
//        options.Conventions.AuthorizePage("/Privacy");
//    });

////viet begin

//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
////viet begin end

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error");
//    app.UseHsts();
//}






//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//// 2. Kích hoạt Middleware xác thực và phân quyền
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapRazorPages();

//app.MapControllers();

//app.Run();
