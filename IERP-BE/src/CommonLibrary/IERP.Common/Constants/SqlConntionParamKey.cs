using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Common.Constants
{
    public class SqlConntionParamKey
    {
        public const string ConnectionStringFormat = "Server={{SERVER_NAME}};Database={{DATABASE_NAME}};User Id={{SQL_USERNAME}};Password={{SQL_PASSWORD}};Max Pool Size=2000;MultipleActiveResultSets=true;Encrypt=False;";

        public const string ServerName = "{{SERVER_NAME}}";

        public const string DatabaseName = "{{DATABASE_NAME}}";

        public const string SqlUser = "{{SQL_USERNAME}}";

        public const string SqlPassword = "{{SQL_PASSWORD}}";
    }
}
