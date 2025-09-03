using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Main
{
    
    public class CashOutflowDto
    {
        public Guid Id { get; set; }

        public long? CreatedAt { get; set; }

        public AppUserDto? UserCreated { get; set; }

        public DictionaryItemDto? Type { get; set; }

        public string Name { get; set; }

        public string Version { get; set; }

        public string FileUrl { get; set; }

        public DictionaryItemDto Status { get; set; }

        public long? ConfirmedAt { get; set; }

        public AppUserDto? UserConfirmed { get; set; }

        public ReportPeriodDto? Period { get; set; }

        public ShoppingCentreShortDto? ShoppingCentre { get; set; }

        public virtual object? DetailData { get; set; }

        public virtual ColumnViewerDto[]? ColumnViewers { get; set; }
    }
}
