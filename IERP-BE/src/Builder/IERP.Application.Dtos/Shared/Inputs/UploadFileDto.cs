using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Shared.Inputs
{
    public class UploadFileDto
    {
        [Required]
        public IFormFile File { get; set; }

        public bool? HasEncrypt { get; set; }
    }
}
