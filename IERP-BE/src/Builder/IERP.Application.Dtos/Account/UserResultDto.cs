using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Account
{
    public class UserResultDto
    {
        public Guid Id { get; set; }

        public Guid UserGroupId { get; set; }

        public long? CreatedAt { get; set; }

        public string? Username { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? DepartmentName { get; set; }

        public string? Description { get; set; }

        public string? AvatarType { get; set; }

        public long? ActivatedAt { get; set; }

        public DictionaryItemDto Status { get; set; }

        public virtual UserGroupDto? UserGroup { get; set; }
    }
}
