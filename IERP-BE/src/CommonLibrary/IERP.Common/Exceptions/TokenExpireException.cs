namespace IERP.Common.Exceptions
{
    public class TokenExpireException : Exception
    {
        public TokenExpireException()
        {
        }

        public TokenExpireException(string errorMessage) : base(errorMessage)
        {
        }
    }
}
