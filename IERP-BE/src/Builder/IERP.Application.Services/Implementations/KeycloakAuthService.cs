using IERP.Application.Dtos.Account;
using IERP.Application.Interfaces;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using static OpenIddict.Abstractions.OpenIddictConstants;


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
			var roles = jwtToken.Claims
				.Where(c => c.Type == "roles")
				.Select(c => c.Value)
				.ToList();
			// build token gọn
			var simplifiedToken = new SimplifiedTokenDto
			{
				iss = jwtToken.Issuer,
				sub = jwtToken.Subject,
				user_code = jwtToken.Claims.FirstOrDefault(c => c.Type == "user_code")?.Value ?? "",
				preferred_username = jwtToken.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value ?? "",
				email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? "",
				org_id = jwtToken.Claims.FirstOrDefault(c => c.Type == "org_id")?.Value ?? "",
				system = jwtToken.Claims.FirstOrDefault(c => c.Type == "system")?.Value ?? "",
				roles = roles,
				iat = long.TryParse(jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat)?.Value, out var iatVal)
			            ? iatVal : DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
				exp = long.TryParse(jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value, out var expVal)
			            ? expVal : DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds()
			};

			var newAccessToken = GenerateCustomJwt(simplifiedToken);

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
                //access_token = newAccessToken,
                access_token = token.access_token,
                expires_in = token.expires_in,
                refresh_expires_in = token.refresh_expires_in,
                refresh_token = token.refresh_token,
                token_type = token.token_type,
				scope = token.scope,
				roles = roles,
				system = token.system,
                user = userInfo
            };
        }
		private string GenerateCustomJwt(SimplifiedTokenDto payload)
		{
			var claims = new List<Claim>();

			// add claims nếu có giá trị
			if (!string.IsNullOrWhiteSpace(payload.sub))
				claims.Add(new Claim(JwtRegisteredClaimNames.Sub, payload.sub));

			if (!string.IsNullOrWhiteSpace(payload.iss))
				claims.Add(new Claim(JwtRegisteredClaimNames.Iss, payload.iss));

			if (!string.IsNullOrWhiteSpace(payload.user_code))
				claims.Add(new Claim("user_code", payload.user_code));

			if (!string.IsNullOrWhiteSpace(payload.preferred_username))
				claims.Add(new Claim("preferred_username", payload.preferred_username));

			if (!string.IsNullOrWhiteSpace(payload.email))
				claims.Add(new Claim("email", payload.email));

			if (!string.IsNullOrWhiteSpace(payload.org_id))
				claims.Add(new Claim("org_id", payload.org_id));

			if (!string.IsNullOrWhiteSpace(payload.system))
				claims.Add(new Claim("system", payload.system));

            // roles
            if (payload.roles != null)
            {
                foreach (var role in payload.roles.Where(r => !string.IsNullOrWhiteSpace(r)))
                {
                    claims.Add(new Claim("roles", role));
                }
            }

            var now = DateTimeOffset.UtcNow;
			var iat = payload.iat > 0 ? DateTimeOffset.FromUnixTimeSeconds(payload.iat) : now;
			var exp = payload.exp > 0 ? DateTimeOffset.FromUnixTimeSeconds(payload.exp) : now.AddMinutes(5);

			claims.Add(new Claim(JwtRegisteredClaimNames.Iat, iat.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64));
			claims.Add(new Claim(JwtRegisteredClaimNames.Exp, exp.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64));

			var expires = payload.exp > 0
				? DateTimeOffset.FromUnixTimeSeconds(payload.exp).UtcDateTime
				: DateTime.UtcNow.AddMinutes(5);

			var token = new JwtSecurityToken(
				issuer: payload.iss,
				audience: "gele-api",
				claims: claims,
				notBefore: DateTime.UtcNow,
				expires: expires
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}

        public async Task<RefreshTokenDto> RefreshTokenKeyCloakAsync(string refreshToken)
        {
            var clientId = _configuration["KeycloakAuth:ClientId"];
            var clientSecret = _configuration["KeycloakAuth:ClientSecret"];
            var authority = _configuration["KeycloakAuth:Authority"];

            var request = new HttpRequestMessage(HttpMethod.Post, $"{authority}/protocol/openid-connect/token");
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken
            });
            request.Content = content;

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var accessToken = doc.RootElement.GetProperty("access_token").GetString();
            var newRefreshToken = doc.RootElement.GetProperty("refresh_token").GetString();

            return new RefreshTokenDto
            {
                AccessToken = accessToken ?? "",
                RefreshToken = newRefreshToken ?? ""
            }; 
        }

		public async Task<bool> ChangePasswordKeyCloakAsync(string userId, string userName, string oldPassword, string newPassword)
		{
			var authority = _configuration["Keycloak:Authority"];
			var clientId = _configuration["Keycloak:ClientId"];
			var clientSecret = _configuration["Keycloak:ClientSecret"];

			// Lấy access token bằng mật khẩu cũ
			var loginParams = new Dictionary<string, string>
			{
				["client_id"] = clientId,
				["grant_type"] = "password",
				["username"] = userName,
				["password"] = oldPassword
			};

			if (!string.IsNullOrEmpty(clientSecret))
			{
				loginParams["client_secret"] = clientSecret;
			}

			var loginContent = new FormUrlEncodedContent(loginParams);
			var loginResponse = await _httpClient.PostAsync($"{authority}/protocol/openid-connect/token", loginContent);
			if (!loginResponse.IsSuccessStatusCode)
			{
				var err = await loginResponse.Content.ReadAsStringAsync();
				throw new Exception($"Old password is incorrect! {err}");
			}

			var loginJson = await loginResponse.Content.ReadAsStringAsync();
			var userToken = JsonDocument.Parse(loginJson).RootElement.GetProperty("access_token").GetString();

			// Gọi API đổi mật khẩu qua account service
			var payload = new
			{
				currentPassword = oldPassword,
				newPassword = newPassword
			};

			var request = new HttpRequestMessage(HttpMethod.Post, $"{authority}/account/credentials/password");
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", userToken);
			request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

			var response = await _httpClient.SendAsync(request);
			var responseContent = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to change password. Status: {response.StatusCode}, Error: {responseContent}");
			}

			return response.IsSuccessStatusCode;
		}

	}
}
