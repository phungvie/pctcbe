using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Common.EntityInterface
{
    [Keyless]
    public class TempNoQueryData
    {
        public string No { get; set; }
    }
}
