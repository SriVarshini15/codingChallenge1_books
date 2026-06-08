using System.ComponentModel.DataAnnotations;

namespace BookApi.DTOs.UserDTOs
{
    public record LoginDto
    (
        [Required]
        [EmailAddress]
        string Email,

        [Required]
        string Password
    );
}


