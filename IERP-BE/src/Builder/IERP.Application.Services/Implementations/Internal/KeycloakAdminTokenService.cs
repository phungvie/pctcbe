using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using IERP.Application.Interfaces.Internal;

namespace IERP.Services.Implementations.Internal
{
    public class KeycloakAdminTokenService : IKeycloakAdminTokenService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private string _cachedToken;
        private DateTime _tokenExpiration;

        public KeycloakAdminTokenService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _tokenExpiration = DateTime.UtcNow;
        }

        public async Task<string> GetAdminAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_cachedToken) && _tokenExpiration > DateTime.UtcNow.AddSeconds(30))
            {
                return _cachedToken;
            }

            return await FetchNewAdminTokenAsync();
        }

        private async Task<string> FetchNewAdminTokenAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var authority = _configuration["KeycloakAdminBff:Authority"];
            var tokenUrl = $"{authority}/protocol/openid-connect/token";

            var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
            request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _configuration["KeycloakAdminBff:ClientId"],
                ["client_secret"] = _configuration["KeycloakAdminBff:ClientSecret"]
            });

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseContent);
            var accessToken = doc.RootElement.GetProperty("access_token").GetString();
            var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();

            _cachedToken = accessToken;
            _tokenExpiration = DateTime.UtcNow.AddSeconds(expiresIn);

            return _cachedToken;
        }
    }
}