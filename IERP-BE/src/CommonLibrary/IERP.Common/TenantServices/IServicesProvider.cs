namespace IERP.Common.TenantServices
{
    public interface IServicesProvider<TInterface>
    {
        TInterface GetInstance(string key);
    }
}
