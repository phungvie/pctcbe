using IERP.Application.Dtos.Account;
using IERP.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;


namespace IERP.Application.Services.Implementations
{
    public class KeycloakAuthService : IKeycloakAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ILogger<KeycloakAuthService> _logger;

        public KeycloakAuthService(
            IConfiguration configuration,
            HttpClient httpClient,
            ILogger<KeycloakAuthService> logger)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
        }

        //public async Task<KeycloakTokenResponseDto?> GetTokenAsync(string username, string password)
        //{
        //    var parameters = new Dictionary<string, string>
        //{
        //    {"client_id", _configuration["KeycloakAuth:ClientId"]},
        //    {"client_secret", _configuration["KeycloakAuth:ClientSecret"]},
        //    {"grant_type", _configuration["KeycloakAuth:GrantType"]},
        //    {"username", username},
        //    {"password", password},
        //    {"scope", _configuration["KeycloakAuth:Scope"]}
        //};

        //    var response = await _httpClient.PostAsync(
        //        $"{_configuration["KeycloakAuth:Authority"]}/protocol/openid-connect/token",
        //        new FormUrlEncodedContent(parameters)
        //    );

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        return null;
        //    }

        //    var content = await response.Content.ReadAsStringAsync();
        //    return JsonSerializer.Deserialize<KeycloakTokenResponseDto>(content);
        //}

        private Dictionary<string, string> BuildTokenRequest(string username, string password)
        {
            return new Dictionary<string, string>
            {
                {"client_id", _configuration["KeycloakAuth:ClientId"]},
                {"client_secret", _configuration["KeycloakAuth:ClientSecret"]},
                {"grant_type", _configuration["KeycloakAuth:GrantType"]},
                {"username", username},
                {"password", password},
                {"scope", _configuration["KeycloakAuth:Scope"]}
            };
        }

        public async Task<KeycloakTokenResponseDto?> GetTokenAsync(string username, string password)
        {
            var parameters = BuildTokenRequest(username, password);
    
            var response = await _httpClient.PostAsync(
                $"{_configuration["KeycloakAuth:Authority"]}/protocol/openid-connect/token",
                new FormUrlEncodedContent(parameters)
            );

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var token = JsonSerializer.Deserialize<KeycloakTokenResponseDto>(content);

            if (token == null) return null;

            // decode access_token để lấy user info
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token.access_token);

            foreach (var claim in jwtToken.Claims)
            {
                _logger.LogInformation("Claim: {Type} = {Value}", claim.Type, claim.Value);
            }

            var userInfo = new UserInfoDto
            {
                id = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value ?? "",
                username = jwtToken.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value ?? "",
                email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? "",
                user_code = jwtToken.Claims.FirstOrDefault(c => c.Type == "user_code")?.Value ?? "", // nếu Keycloak có custom claim
                org_id = jwtToken.Claims.FirstOrDefault(c => c.Type == "org_id")?.Value ?? "",
                org_name = jwtToken.Claims.FirstOrDefault(c => c.Type == "org_name")?.Value ?? "",
                roles = jwtToken.Claims.Where(c => c.Type == "roles" || c.Type == "realm_access")
                                       .Select(c => c.Value)
                                       .ToList()
            };

            return new KeycloakTokenResponseDto
            {
                access_token = token.access_token,
                expires_in = token.expires_in,
                refresh_expires_in = token.refresh_expires_in,
                refresh_token = token.refresh_token,
                token_type = token.token_type,
                scope = token.scope,
                system = "HRM",
                user = userInfo
            };
        }



    }
}
