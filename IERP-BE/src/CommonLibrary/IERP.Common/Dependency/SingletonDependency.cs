using Microsoft.Extensions.DependencyInjection;

namespace IERP.Common.Dependency
{
    public static class SingletonDependency<T>
    {
        public static T Instance => LazyInstance.Value;

        private static readonly Lazy<T> LazyInstance;

        static SingletonDependency()
        {
            LazyInstance = new Lazy<T>(() => ServiceLocator.ServiceProvider.GetService<T>(), true);
        }
    }
}
