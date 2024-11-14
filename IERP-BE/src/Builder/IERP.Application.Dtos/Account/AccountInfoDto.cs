namespace IERP.Application.Dtos.Account
{
    public class AccountInfoDto
    {
        public Guid Id { get; set; }

        public string? Username { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? DepartmentName { get; set; }

        public string? Description { get; set; }

        public string? AvatarType { get; set; }

        public bool? HasRequireChangePassword { get; set; }

        public IEnumerable<ModuleDto> Permissions { get; set; }
    }
}
