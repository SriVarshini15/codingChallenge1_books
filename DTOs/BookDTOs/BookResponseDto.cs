namespace BookApi.DTOs.BookDTOs
{
    public record BookResponseDto
    (
        int BookId,
        string Title,
        string Author,
        string ISBN,
        int PublicationYear
    );
}