namespace IERP.Application.Dtos.Common
{
    public class GenerateNumberingDto
    {
        public string NewObjectNo { get; set; }

        public string Type { get; set; }

        public ConfigNumberingDto Numbering { get; set; }
    }
}
