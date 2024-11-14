using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class RatingPointDto
    {
        public Guid Id { get; set; }

        public int? Rate { get; set; }

        public DictionaryItemDto? Type { get; set; }

        public DictionaryItemDto? Status { get; set; }

        public bool? IsActive { get; set; }
    }
}
