using Microsoft.Extensions.DependencyInjection;

namespace IERP.Common.Dependency
{
    public static class ScopeDependency<T>
    {
        public static T Instance => ServiceLocator.ServiceProvider.GetRequiredService<T>();
    }
}
