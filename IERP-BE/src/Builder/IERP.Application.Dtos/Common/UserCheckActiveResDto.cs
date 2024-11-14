using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class UserCheckActiveResDto
    {
        public bool IsActive { get; set; }

        public bool? HasRequireChangePassword { get; set; }

        public DateTime? RequireChangePasswordDate { get; set; }
    }
}
