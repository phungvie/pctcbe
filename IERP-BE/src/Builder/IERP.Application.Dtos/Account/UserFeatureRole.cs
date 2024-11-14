namespace IERP.Application.Dtos.Account
{
    public class UserFeatureRole
    {
        public Guid UserGroupId { get; set; }

        public bool IsAdmin { get; set; }

        public string? FeatureName { get; set; }

        public string? FeatureRoles { get; set; }
    }
}
