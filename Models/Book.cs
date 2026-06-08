using System.ComponentModel.DataAnnotations;

namespace BookApi.Models;

public class Book
{
    public int BookId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Range(1000, 9999)]
    public int PublicationYear { get; set; }
}