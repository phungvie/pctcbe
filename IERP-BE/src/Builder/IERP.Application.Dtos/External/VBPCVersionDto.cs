using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.External
{
    public class VBPCVersionDto
    {
        public int Year { get; set; }

        public string? BPCVersion { get; set; }
    }
}
