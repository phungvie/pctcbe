namespace IERP.Application.Dtos.Common.Inputs
{
    public class CFCodeUpdateDto
    {
        public Guid Id { get; set; }

        public string No { get; set; }

        public string Name { get; set; }

        public string? CFType { get; set; }

        public string? CFGroup { get; set; }

        public string? ActionType { get; set; }

        public string? ActionDetail { get; set; }
    }
}
