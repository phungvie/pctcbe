namespace IERP.Application.Dtos.Account
{
    public class UserDataPermissionResultDto
    {
        public Guid UserId { get; set; }

        public virtual ICollection<UserDataPermissionDto> Permissions { get; set; }
    }
}
