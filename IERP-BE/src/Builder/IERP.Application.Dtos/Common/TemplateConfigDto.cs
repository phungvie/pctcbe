namespace IERP.Application.Dtos.Common
{
    public class TemplateConfigDto
    {
        public Guid Id { get; set; }

        public string Type { get; set; }

        public bool IsRequiredPeriod { get; set; } = false;

        public bool? IsRequiredPeriodWhenExport { get; set; } = false;

        public string PeriodType { get; set; }
    }
}
