using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Account;

namespace IERP.Application.Dtos.Common
{
    public class ExecuteSPHistoryDto
    {
        public Guid Id { get; set; }

        public long? ExecutedAt { get; set; }

        public AppUserDto? CreatedByUser { get; set; }

        public string? StoredProcedureName { get; set; }

        public string? ExecuteParams { get; set; }

        public bool? IsSuccess { get; set; }

        public string? ErrorMsg { get; set; }
    }
}
