using IERP.Common.Enums;

namespace IERP.Application.Dtos.Account
{
    public class LoginResult
    {
        public LoginResultType Result { get; private set; }

        public JwtTokenResultDto TokenResult { get; private set; }

        public LoginResult(LoginResultType result)
        {
            Result = result;
        }

        public LoginResult(JwtTokenResultDto tokenResult)
            : this(LoginResultType.Success)
        {
            TokenResult = tokenResult;
        }
    }
}
