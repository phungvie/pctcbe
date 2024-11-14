using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("ShoppingCentres", Schema = "cmn")]
    public class ShoppingCentre : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string? No { get; set; }


        public string? Name { get; set; }

        public string? Acronym { get; set; }

        public string? ScModel { get; set; }

        public DateTime? OpeningDate { get; set; }

        public int? OpeningYear { get; set; }



        public string? Province { get; set; }

        public string? Region { get; set; }


    }
}
