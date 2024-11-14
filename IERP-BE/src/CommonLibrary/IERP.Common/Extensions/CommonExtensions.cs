namespace Hrm.Common.Extensions
{
    public static class CommonExtensions
    {
        public static TOut IfNotNull<TIn, TOut>(this TIn value, Func<TIn, TOut> innerProperty)
            where TIn : class
            where TOut : class
        {
            return value == null ? null : innerProperty(value);
        }
    }
}
