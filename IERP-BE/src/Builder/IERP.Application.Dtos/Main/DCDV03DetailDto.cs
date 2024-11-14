namespace IERP.Application.Dtos.Main
{
    public class DCDV03DetailDto
    {
        public Guid Id { get; set; }

        public string? FullName { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        public int SortOrder { get; set; }

        public virtual IEnumerable<DCDV03DetailQuestionDto> DetailQuestions { get; set; }
    }
}
