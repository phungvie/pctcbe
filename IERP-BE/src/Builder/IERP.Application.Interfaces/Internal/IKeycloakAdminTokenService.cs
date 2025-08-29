namespace IERP.Application.Interfaces.Internal
{
    public interface IKeycloakAdminTokenService
    {
        Task<string> GetAdminAccessTokenAsync();
    }
}