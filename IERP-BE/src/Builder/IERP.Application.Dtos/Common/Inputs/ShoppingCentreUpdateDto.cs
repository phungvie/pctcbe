using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class ShoppingCentreUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

     
        [Required]
        public long? OpeningDate { get; set; }

      

        [Required]
        public string Region { get; set; }

    }
}
