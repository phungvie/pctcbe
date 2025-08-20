using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class TemplateUploadReqDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string TemplateType { get; set; }
    }
}
