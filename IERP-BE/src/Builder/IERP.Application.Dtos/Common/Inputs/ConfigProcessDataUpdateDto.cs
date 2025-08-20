using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class ConfigProcessDataUpdateDto
    {
        public Guid? Id { get; set; }

        public string? ActionName { get; set; }

        public string? ButtonName { get; set; }

        public string? StoredProcedureName { get; set; }

        public Guid[] UserGroupIds { get; set; }

        public ConfigProcessDataSPParamDto[]? ConfigProcessDataSPParams { get; set; }
    }
}
