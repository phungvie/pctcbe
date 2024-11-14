using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Account;

namespace IERP.Application.Dtos.Common
{
    public class ConfigProcessDataPerDto
    {
        public Guid? Id { get; set; }    

        public UserGroupShortDto UserGroup { get; set; }
    }
}
