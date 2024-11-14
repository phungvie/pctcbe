using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class ProcessActionResultDto
    {
        public Guid Id { get; set; }

        public string ButtonName { get; set; }   
        
        public string ActionName { get; set; }    
    }
}
