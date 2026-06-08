using System.ComponentModel.DataAnnotations;
namespace BookApi.DTOs.UserDTOs
{
    public record RegisterUserDto
    (
        [Required]
        string Username,

        [Required]
        [EmailAddress]
        string Email,

        [Required]
        string Password,

        [Required]
        int RoleId
    );
}
