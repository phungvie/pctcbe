using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class QuestionUpdateOrderDto
    {
        [Required]
        public string ChangeType { get; set; }

        [Required]
        public Guid Id { get; set; }
    }
}
