using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class QuestionDto
    {
        public Guid Id { get; set; }

        //public string? No { get; set; }

        public string? Heading { get; set; }

        public string? QsGroup { get; set; }

        public string? CustomerGroup { get; set; }

        public DictionaryItemDto? Status { get; set; }

        public bool? IsActive { get; set; }

        public int SortOrder { get; set; }
        public string? Department { get; set; }
    }
}
