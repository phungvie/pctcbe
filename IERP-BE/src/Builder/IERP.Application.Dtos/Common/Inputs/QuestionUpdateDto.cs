using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class QuestionUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Heading { get; set; }

        [Required]
        public string QsGroup { get; set; }

        [Required]
        public string CustomerGroup { get; set; }
        public string? Department { get; set; }
    }
}
