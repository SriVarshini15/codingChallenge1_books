using BookApi.DTOs.BookDTOs;

namespace BookApi.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookResponseDto>> GetAllAsync();

        Task<BookResponseDto> GetByIsbnAsync(string isbn);

        Task<BookResponseDto> CreateAsync(CreateBookDto dto);

        Task UpdateAsync(string isbn, UpdateBookDto dto);

        Task DeleteAsync(string isbn);
    }
}