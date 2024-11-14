using Newtonsoft.Json.Linq;

namespace IERP.Application.Interfaces.Internal
{
    public interface ICaptchaValidator
    {
        Task<bool> IsCaptchaPassedAsync(string token);

        Task<JObject> GetCaptchaResultDataAsync(string token);

        void UpdateSecretKey(string key);
    }
}
