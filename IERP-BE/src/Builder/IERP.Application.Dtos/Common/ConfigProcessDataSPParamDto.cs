using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class ConfigProcessDataSPParamDto
    {
        public Guid? Id { get; set; }

        public string? ParamName { get; set; }

        public string? DataType { get; set; }

        public bool IsRequired { get; set; } = false;

        public string? Description { get; set; }

        public int SortOrder { get; set; }
    }
}
