namespace IERP.Common.EntityInterface
{
    public interface IEntityBase<TKey> : IEntityBase
    {
        TKey Id { get; set; }
    }
}
