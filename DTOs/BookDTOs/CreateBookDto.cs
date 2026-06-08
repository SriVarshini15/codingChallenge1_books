using System.ComponentModel.DataAnnotations;

namespace BookApi.DTOs.BookDTOs
{

    public record CreateBookDto
    (
        [Required]
        string Title,

        [Required]
        string Author,

        [Required]
        string ISBN,

        int PublicationYear
    );
}