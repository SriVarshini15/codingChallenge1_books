using BookApi.DTOs.BookDTOs;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(
            IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>>
            GetAll()
        {
            return Ok(
                await _bookService.GetAllAsync());
        }

        [HttpGet("{isbn}")]
        public async Task<ActionResult<BookResponseDto>>
            GetByIsbn(string isbn)
        {
            return Ok(
                await _bookService.GetByIsbnAsync(isbn));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BookResponseDto>>
            Create(CreateBookDto dto)
        {
            var book =
                await _bookService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetByIsbn),
                new { isbn = book.ISBN },
                book);
        }

        [HttpPut("{isbn}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Update(
                string isbn,
                UpdateBookDto dto)
        {
            await _bookService.UpdateAsync(
                isbn,
                dto);

            return NoContent();
        }

        [HttpDelete("{isbn}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Delete(string isbn)
        {
            await _bookService.DeleteAsync(isbn);

            return NoContent();
        }
    }
}