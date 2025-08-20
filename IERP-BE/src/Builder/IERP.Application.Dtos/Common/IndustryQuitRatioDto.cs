namespace IERP.Application.Dtos.Common
{
    public class IndustryQuitRatioDto
    {
        public Guid Id { get; set; }

        public double? Ratio { get; set; }

        public ReportPeriodDto? ReportPeriod { get; set; }
    }
}
