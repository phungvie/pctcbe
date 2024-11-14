namespace IERP.Application.Interfaces.Internal
{
    public interface ITokenManager
    {
        Task<bool> IsCurrentActiveToken();

        Task DeactivateAsync();

        Task DeactivateInstanceAsync(string tokenInstanceId);
    }
}
