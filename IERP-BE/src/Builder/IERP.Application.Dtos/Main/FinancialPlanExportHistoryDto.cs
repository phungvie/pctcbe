using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Account;

namespace IERP.Application.Dtos.Main
{
    public class FinancialPlanExportHistoryDto
    {
        public Guid Id { get; set; }
        
        public long? CreatedAt { get; set; }

        public long? ModifiedAt { get; set; }

        public string Name { get; set; }

        public string ReportDate { get; set; }

        public int BeginYear { get; set; }

        public int EndYear { get; set; }

        public string? Version { get; set; }

        public string? FileUrl { get; set; }

        public DictionaryItemDto? Status { get; set; }

        public long? ConfirmedAt { get; set; }

        public long? ApprovedAt { get; set; }

        public virtual AppUserDto? UserCreated { get; set; }

        public virtual AppUserDto? UserConfirmed { get; set; }

        public virtual AppUserDto? UserApproved { get; set; }
    }
}
