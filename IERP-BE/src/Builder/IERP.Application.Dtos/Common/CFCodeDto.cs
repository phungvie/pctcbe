using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class CFCodeDto
    {
        public Guid Id { get; set; }

        public string No { get; set; }

        public string Name { get; set; }

        public DictionaryItemDto? CFType { get; set; }

        public DictionaryItemDto? CFGroup { get; set; }

        public DictionaryItemDto? ActionType { get; set; }

        public string? ActionDetail { get; set; }
    }
}
