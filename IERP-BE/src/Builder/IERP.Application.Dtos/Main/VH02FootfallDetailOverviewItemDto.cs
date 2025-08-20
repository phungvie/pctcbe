using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Main
{
    public class VH02FootfallDetailOverviewItemDto
    {
        public Guid Id { get; set; }

        public long Date { get; set; }

        public DictionaryItemDto Status { get; set; }
    }
}
