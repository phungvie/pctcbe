namespace IERP.Common.EntityInterface
{
    public interface IUpdatedUserAuditableEntity
    {
        Guid? ModifiedBy { get; set; }
    }
}
