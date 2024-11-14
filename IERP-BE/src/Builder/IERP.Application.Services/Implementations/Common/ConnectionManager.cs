using IERP.Application.Interfaces.Common;

namespace IERP.Application.Services.Implementations.Common
{
    public class ConnectionManager : IConnectionManager
    {
        private static Dictionary<Guid, List<string>> _userConnectionDics = new Dictionary<Guid, List<string>>();

        private static string _connectionLocker = string.Empty;

        public void KeepUserConnection(Guid userId, string connectionId)
        {
            lock (_connectionLocker)
            {
                if (!_userConnectionDics.ContainsKey(userId))
                {
                    _userConnectionDics[userId] = new List<string>();
                }
                _userConnectionDics[userId].Add(connectionId);
            }
        }

        public void RemoveUserConnection(string connectionId)
        {
            //Remove the connectionId of user 
            lock (_connectionLocker)
            {
                foreach (var userId in _userConnectionDics.Keys)
                {
                    if (_userConnectionDics.ContainsKey(userId))
                    {
                        if (_userConnectionDics[userId].Contains(connectionId))
                        {
                            _userConnectionDics[userId].Remove(connectionId);
                            break;
                        }
                    }
                }
            }
        }

        public List<string> GetUserConnections(Guid userId)
        {
            var conn = new List<string>();
            lock (_connectionLocker)
            {
                conn = _userConnectionDics[userId];
            }
            return conn;
        }


        public Dictionary<Guid, List<string>> GetUserConnections(IList<Guid> userIds)
        {
            var conn = new Dictionary<Guid, List<string>>();
            lock (_connectionLocker)
            {
                conn = _userConnectionDics.Where(key => userIds.Contains(key.Key)).ToDictionary(x => x.Key, x => x.Value);
            }
            return conn;
        }
    }
}
