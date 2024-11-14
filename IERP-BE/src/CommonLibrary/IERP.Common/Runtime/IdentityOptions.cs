namespace IERP.Common.Runtime
{
    public class IdentityOptions
    {
        public int MaxFailedAccessAttempts { get; set; }

        public int? MaxExpiredDays { get; set; } = 45;
    }
}
