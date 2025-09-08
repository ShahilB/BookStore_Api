using Microsoft.AspNetCore.Mvc;
using BookstoreApi.Models;
using BookstoreApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookstoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookstoreContext _context;
        public BooksController(BookstoreContext context)
        {
            _context = context;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            return await _context.Books.ToListAsync();
        }

        // GET: api/books/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(Book book)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _context.Authors.AnyAsync(a => a.Id == book.AuthorId))
                return BadRequest($"Author with Id {book.AuthorId} does not exist.");
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        // PUT: api/books/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            if (id != updatedBook.Id)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _context.Authors.AnyAsync(a => a.Id == updatedBook.AuthorId))
                return BadRequest($"Author with Id {updatedBook.AuthorId} does not exist.");
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();
            book.Title = updatedBook.Title;
            book.AuthorId = updatedBook.AuthorId;
            book.PublicationYear = updatedBook.PublicationYear;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/books/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
