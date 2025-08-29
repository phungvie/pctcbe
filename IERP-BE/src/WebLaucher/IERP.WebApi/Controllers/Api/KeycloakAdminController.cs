using IERP.Application.Interfaces.Internal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using IERP.WebApi.Controllers;

[ApiController]
[Route("api/admin/keycloak")]
[Authorize] 
public class KeycloakAdminController : BaseApiController
{
    private readonly IKeycloakAdminTokenService _tokenService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public KeycloakAdminController(
        IKeycloakAdminTokenService tokenService,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _tokenService = tokenService;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

[HttpGet("users")]
public async Task<IActionResult> GetUsers([FromQuery] string realm, [FromQuery] string search="")
{
    try
    {
        var adminToken = await _tokenService.GetAdminAccessTokenAsync();

        var authority = _configuration["KeycloakAdminBff:URL"];

        if (string.IsNullOrEmpty(authority) || string.IsNullOrEmpty(realm))
        {
            return StatusCode(500, "Keycloak 'Authority' or 'Realm' is not configured in appsettings.json.");
        }

        var adminApiUrl = $"{authority}/admin/realms/{realm}/users?search={search}";
        
        var client = _httpClientFactory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Get, adminApiUrl);
        
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode(); 

        var content = await response.Content.ReadAsStringAsync();
        
        var users = System.Text.Json.JsonDocument.Parse(content);
        return Ok(users);
    }
    catch (HttpRequestException httpEx)
    {
        return StatusCode(500, $"An HTTP error occurred: {httpEx.Message}");
    }
    catch (Exception ex)
    {
        return StatusCode(500, "An error occurred while communicating with Keycloak Admin API.");
    }
}
}