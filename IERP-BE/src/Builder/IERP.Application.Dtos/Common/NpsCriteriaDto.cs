using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class NpsCriteriaDto
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }

        public double? QtyMin { get; set; }

        public double? QtyMax { get; set; }

        public string? Color { get; set; }

        public DictionaryItemDto? Status { get; set; }

        public bool? IsActive { get; set; }
    }
}
