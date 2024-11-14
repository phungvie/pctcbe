using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Account
{
    public class FeatureDto
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public byte? SortOrder { get; set; }

        public bool? IsAdmin { get; set; }

        public DictionaryItemDto ViewPermission { get; set; }

        public DictionaryItemDto CreatePermission { get; set; }

        public DictionaryItemDto ManagerPermission { get; set; }

        public DictionaryItemDto ApprovePermission { get; set; }

        public DictionaryItemDto OtherPermission { get; set; }
    }
}
