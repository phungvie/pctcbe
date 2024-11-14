namespace IERP.Common.EntityInterface
{
    public interface IFullEntity<TKey> : IEntityBase<TKey>, ISoftDeletableEntity, IAuditableEntity
    {
    }
}
