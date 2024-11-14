namespace IERP.Application.Dtos.Account
{
    public class UserGroupDto
    {
        public Guid Id { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsAdmin { get; set; }

        public virtual IEnumerable<ModuleDto> Modules { get; set; }
    }
}
