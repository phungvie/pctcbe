namespace IERP.Common.Enums
{
    public enum LoginResultType : byte
    {
        Success = 1,

        InvalidUserNameOrPassword,

        UserIsNotActive,

        UserInActive,

        UserIsLockedByPasswordExpired,

        UserIsLockedForIncorrectPassword
    }
}
