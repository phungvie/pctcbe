using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var keycloakConfig = builder.Configuration.GetSection("Keycloak");
var apiBase = keycloakConfig["ApiBase"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie()
.AddOpenIdConnect(options =>
{
    options.Authority = keycloakConfig["Authority"];
    options.ClientId = keycloakConfig["ClientId"];
    options.ClientSecret = keycloakConfig["ClientSecret"];
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.SaveTokens = true;
    options.RequireHttpsMetadata = false;
    options.Events = new OpenIdConnectEvents
    {
        OnTokenResponseReceived = context =>
        {
            if (context.TokenEndpointResponse != null)
            {
                var access = context.TokenEndpointResponse.AccessToken;
                var refresh = context.TokenEndpointResponse.RefreshToken;
                if (!string.IsNullOrEmpty(access))
                    context.HttpContext.Session.SetString("access_token", access);
                if (!string.IsNullOrEmpty(refresh))
                    context.HttpContext.Session.SetString("refresh_token", refresh);
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddHttpClient("api", client =>
{
    if (!string.IsNullOrEmpty(apiBase))
        client.BaseAddress = new Uri(apiBase);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/login", async context =>
{
    await context.ChallengeAsync(OpenIdConnectDefaults.AuthenticationScheme, new AuthenticationProperties
    {
        RedirectUri = "/"
    });
});

app.MapGet("/logout", async context =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme, new AuthenticationProperties
    {
        RedirectUri = "/"
    });
});

app.MapGet("/refresh", async context =>
{
    var refreshToken = context.Session.GetString("refresh_token");
    if (string.IsNullOrEmpty(refreshToken))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    using var client = new HttpClient();
    var response = await client.PostAsync($"{keycloakConfig["Authority"]}/protocol/openid-connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
    {
        ["client_id"] = keycloakConfig["ClientId"]!,
        ["client_secret"] = keycloakConfig["ClientSecret"]!,
        ["grant_type"] = "refresh_token",
        ["refresh_token"] = refreshToken!
    }));

    if (!response.IsSuccessStatusCode)
    {
        context.Response.StatusCode = (int)response.StatusCode;
        return;
    }

    using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    var access = doc.RootElement.GetProperty("access_token").GetString();
    var refresh = doc.RootElement.GetProperty("refresh_token").GetString();

    context.Session.SetString("access_token", access!);
    context.Session.SetString("refresh_token", refresh!);

    context.Response.StatusCode = StatusCodes.Status204NoContent;
});

app.Map("/api/{**path}", async context =>
{
    var token = context.Session.GetString("access_token");
    if (string.IsNullOrEmpty(token))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    var client = context.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("api");

    var forwardPath = context.Request.Path.ToString().Substring("/api".Length) + context.Request.QueryString;
    var requestMessage = new HttpRequestMessage(new HttpMethod(context.Request.Method), forwardPath);

    foreach (var header in context.Request.Headers)
    {
        if (!requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray()))
        {
            if (requestMessage.Content == null)
                requestMessage.Content = new StreamContent(context.Request.Body);
            requestMessage.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
        }
    }

    if (context.Request.ContentLength > 0 && requestMessage.Content == null)
    {
        requestMessage.Content = new StreamContent(context.Request.Body);
    }

    requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

    var responseMessage = await client.SendAsync(requestMessage);

    context.Response.StatusCode = (int)responseMessage.StatusCode;
    foreach (var header in responseMessage.Headers)
        context.Response.Headers[header.Key] = header.Value.ToArray();
    foreach (var header in responseMessage.Content.Headers)
        context.Response.Headers[header.Key] = header.Value.ToArray();

    await responseMessage.Content.CopyToAsync(context.Response.Body);
}).RequireAuthorization();

app.Run();

