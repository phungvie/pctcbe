namespace IERP.Application.Interfaces
{
    public interface IDataPermissionService
    {
        Task<IList<Guid>> GetShoppingCentrePermissionAsync(string moduleName);

        Task<IList<Guid>> GetShoppingCentrePermissionByUserAsync(string moduleName, Guid? userId);
    }
}
