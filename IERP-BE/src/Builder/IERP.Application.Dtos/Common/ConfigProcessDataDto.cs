using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Account;

namespace IERP.Application.Dtos.Common
{
    public class ConfigProcessDataDto
    {
        public Guid Id { get; set; }

        public string? ActionName { get; set; }

        public string? ButtonName { get; set; }

        public string? StoredProcedureName { get; set; }

        public UserGroupShortDto[] UserGroupPers { get; set; }

        public ConfigProcessDataSPParamDto[] ConfigProcessDataSPParams { get; set; }
    }
}
