using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.External
{
    [Keyless]
    public class VBPCVersion : IEntityBase
    {
        [Column(name: "YEAR")]
        public int Year { get; set; }

        [Column("VERSION")]
        public string? BPCVersion { get; set; }
    }
}