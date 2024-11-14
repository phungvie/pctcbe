using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Net;
using IERP.Application.Interfaces.Internal;

namespace IERP.Services.Implementations.Internal
{
    public class GoogleReCaptchaValidator : ICaptchaValidator
    {
        private readonly HttpClient _httpClient;

        private string _remoteAddress;

        private string _secretKey;

        private readonly double _minimumScore;

        private bool _enableUseReCaptcha;

        public GoogleReCaptchaValidator(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _enableUseReCaptcha = configuration.GetValue<bool>("CaptChaOptions:Enable");
            _remoteAddress = configuration["CaptChaOptions:VerifyURL"];
            _secretKey = configuration["CaptChaOptions:SecretKey"];
            _minimumScore = configuration.GetValue<double>("CaptChaOptions:MinimumScore");

        }

        public async Task<bool> IsCaptchaPassedAsync(string token)
        {
            if (_enableUseReCaptcha != true)
                return true;

            dynamic response = await GetCaptchaResultDataAsync(token);
            if (response.success == "true")
            {
                return System.Convert.ToDouble(response.score) >= _minimumScore;
            }
            return false;
        }

        public async Task<JObject> GetCaptchaResultDataAsync(string token)
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", _secretKey),
                new KeyValuePair<string, string>("response", token)
            });
            var res = await _httpClient.PostAsync(_remoteAddress, content);
            if (res.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException(res.ReasonPhrase);
            }
            var jsonResult = await res.Content.ReadAsStringAsync();
            return JObject.Parse(jsonResult);
        }

        public void UpdateSecretKey(string key)
        {
            _secretKey = key;
        }
    }
}
