namespace IERP.Application.Dtos.Account
{
    public class ModuleDto
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public byte? SortOrder { get; set; }

        public IEnumerable<FeatureDto> Features { get; set; }
    }
}
