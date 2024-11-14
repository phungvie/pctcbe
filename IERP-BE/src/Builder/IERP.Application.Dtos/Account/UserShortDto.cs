using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Account
{
    public class UserShortDto
    {
        public Guid Id { get; set; }

        public string? FullName { get; set; }
    }
}
