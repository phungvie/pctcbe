namespace IERP.Application.Dtos.Main
{
    public class DCDV03DetailQuestionDto
    {
        public Guid Id { get; set; }

        public string? Heading { get; set; }

        public string? QsGroup { get; set; }

        public string? CustomerGroup { get; set; }

        public double? Value { get; set; }

        public int QuestionSortOrder { get; set; }

        public int SortOrder { get; set; }
    }
}
