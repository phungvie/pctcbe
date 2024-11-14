using System.Text;
using IERP.Common.Extensions;

namespace IERP.Common.Runtime
{
    public class RedisOptions
    {
        public IList<RedisEndPoint> EndPoints { get; set; }

        public bool AllowAdmin { get; set; }

        public bool Ssl { get; set; }

        public string Password { get; set; }

        public int ExpiresIn { get; set; }

        public int RsaExpiresIn { get; set; }

        public int EnablementExpiresIn { get; set; }

        public int ConnectTimeout { get; set; }

        public int SyncTimeout { get; set; }

        public int ConnectRetry { get; set; }

        public int Database { get; set; }

        public string ConnectionString => GetConnectionString();

        private string GetConnectionString()
        {
            var strConnection = new StringBuilder();
            strConnection.AppendJoin(",", EndPoints.Select(x => string.Format("{0}:{1}", x.Host, x.Port)));
            strConnection.Append($",allowAdmin={AllowAdmin}");
            strConnection.Append($",ssl={Ssl}");
            if (!Password.IsNullOrWhiteSpace())
                strConnection.Append($",password={Password}");
            return strConnection.ToString();
        }
    }
}
