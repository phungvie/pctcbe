using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class ReportPeriodDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public DictionaryItemDto? Type { get; set; }

        public int? Year { get; set; }

        public int? Month { get; set; }

        public string? BPCVersion { get; set; }

        public DictionaryItemDto? Status { get; set; }

        public DictionaryItemDto? FinancialPlanStatus { get; set; }
        public DictionaryItemDto? OperationalManagementStatus { get; set; }
        public DictionaryItemDto? EstimateBusinessResultStatus { get; set; }

    }
}
