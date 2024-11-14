using System.ComponentModel.DataAnnotations;

namespace IERP.Common.EntityInterface
{
    public class TempIdQueryData
    {
        [Key]
        public Guid Id { get; set; }
    }
}
