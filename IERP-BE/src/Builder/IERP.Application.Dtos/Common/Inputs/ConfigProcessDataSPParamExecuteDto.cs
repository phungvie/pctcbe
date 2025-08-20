using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class ConfigProcessDataSPParamExecuteDto
    {
        public string? ParamName { get; set; }

        public object? DataValue { get; set; }
    }
}
