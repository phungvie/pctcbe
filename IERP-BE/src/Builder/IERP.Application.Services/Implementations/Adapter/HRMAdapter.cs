using IERP.Application.Interfaces.IAdapter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IERP.Application.Services.Implementations.Adapter
{
	public class HRMAdapter : IHRMAdapter
	{
		private readonly HttpClient _httpClient;
		public HRMAdapter(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<List<string>> GetRolesAsync(string accessToken, string username)
		{
			// Gọi API HRM với Bearer token
			var request = new HttpRequestMessage(HttpMethod.Get, $"https://hrm.api/roles?username={username}");
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

			var response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
			{
				var error = await response.Content.ReadAsStringAsync();
				throw new Exception($"HRM API error: {error}");
			}

			var content = await response.Content.ReadAsStringAsync();
			return JsonSerializer.Deserialize<List<string>>(content, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? new List<string>();
		}
	}
}
