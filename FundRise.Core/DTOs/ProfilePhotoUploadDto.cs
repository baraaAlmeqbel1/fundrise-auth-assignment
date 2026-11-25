
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs
{
    public class ProfilePhotoUploadDto
    {
        [Required]
        public IFormFile Photo { get; set; } = null!;
    }
}
