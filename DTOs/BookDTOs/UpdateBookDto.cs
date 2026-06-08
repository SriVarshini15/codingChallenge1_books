using System.ComponentModel.DataAnnotations;
namespace BookApi.DTOs.BookDTOs
{
    public record UpdateBookDto
    (
        [Required]
        string Title,

        [Required]
        string Author,

        int PublicationYear
    );
}


