using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class SPParamExecuteResDto
    {
        public bool IsSucess { get; set; }

        public long? ElapsedMilliseconds { get; set; }

        public string? ErrorMsg { get; set; }
    }
}
