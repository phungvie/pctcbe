namespace IERP.Common.Runtime.Session
{
    public interface IApiSession
    {
        Guid? UserId { get; }

        string FullName { get; }

        string IpAddress { get; }

        string DeviceName { get; }

        TimeZoneInfo TimeZone { get; }
    }
}
