namespace IERP.Common.EntityInterface
{
    public interface ICreatedUserAuditableEntity
    {
        Guid? CreatedBy { get; set; }
    }
}
