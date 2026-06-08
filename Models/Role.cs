using System.ComponentModel.DataAnnotations;

namespace BookApi.Models;

public class Role
{
    public int RoleId { get; set; }

    [Required]
    [StringLength(50)]
    public string RoleName { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}