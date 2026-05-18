using System.ComponentModel.DataAnnotations;

namespace SmartProposalsApi.DTOs
{
    public class InviteUserRequest
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
