namespace IERP.Application.Interfaces.Common
{
    public interface IConnectionManager
    {
        void KeepUserConnection(Guid userId, string connectionId);

        void RemoveUserConnection(string connectionId);

        List<string> GetUserConnections(Guid userId);

        Dictionary<Guid, List<string>> GetUserConnections(IList<Guid> userIds);
    }
}
