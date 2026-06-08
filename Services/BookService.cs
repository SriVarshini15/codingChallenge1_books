using BookApi.Data;
using BookApi.DTOs.BookDTOs;
using BookApi.Exceptions;
using BookApi.Models;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{

    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookResponseDto>> GetAllAsync()
        {
            return await _context.Books
                .Select(b => new BookResponseDto(
                    b.BookId,
                    b.Title,
                    b.Author,
                    b.ISBN,
                    b.PublicationYear))
                .ToListAsync();
        }

        public async Task<BookResponseDto> GetByIsbnAsync(string isbn)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.ISBN == isbn);

            if (book is null)
                throw new NotFoundException("Book not found.");

            return new BookResponseDto(
                book.BookId,
                book.Title,
                book.Author,
                book.ISBN,
                book.PublicationYear);
        }

        public async Task<BookResponseDto> CreateAsync(CreateBookDto dto)
        {
            bool exists = await _context.Books
                .AnyAsync(x => x.ISBN == dto.ISBN);

            if (exists)
                throw new BadRequestException("ISBN already exists.");

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                PublicationYear = dto.PublicationYear
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return new BookResponseDto(
                book.BookId,
                book.Title,
                book.Author,
                book.ISBN,
                book.PublicationYear);
        }

        public async Task UpdateAsync(
            string isbn,
            UpdateBookDto dto)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.ISBN == isbn);

            if (book is null)
                throw new NotFoundException("Book not found.");

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublicationYear = dto.PublicationYear;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string isbn)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.ISBN == isbn);

            if (book is null)
                throw new NotFoundException("Book not found.");

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();
        }
    }
}