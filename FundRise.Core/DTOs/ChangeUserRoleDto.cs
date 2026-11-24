
using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs
{
    public class ChangeUserRoleDto
    {
        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
