using BookStoreWepApp.Interfaces.Services;
using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using Microsoft.AspNetCore.Mvc;

namespace PracticeWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> AddBookAsync([FromBody] BookRequest CreateBook)
        {
            if (CreateBook == null)
                return BadRequest("Book data is required");

            var createdBook = await _bookService.AddBookAsync(CreateBook);
            if (createdBook == null)
                return BadRequest("Unable to create book. Confirm AuthorId and CategoryId.");
            return CreatedAtAction(nameof(GetBookById), new { BookId = createdBook.BookId }, createdBook);

        }

        [HttpGet("{BookId:int}")]
        public async Task<IActionResult> GetBookById(int BookId)
        {
            var book = await _bookService.GetBookByIdAsync(BookId);
            if (book == null)
                return NotFound($"No book found with ID {BookId}");
            return Ok(book);
        }

        [HttpGet("allBooks")]
        public async Task<IActionResult> GetAllBook()
        {
            var allBooks = await _bookService.GetAllBooksAsync();
            return Ok(allBooks);
        }

        [HttpPut("update/{BookId}")]
        public async Task<IActionResult> UpdateBooksAsync(int BookId, [FromBody] BookRequest UpdateBook)
        {
            if (UpdateBook == null)
                return BadRequest("Book data is required.");

            var updated = await _bookService.UpdateBooksAsync(BookId, UpdateBook);
            if (updated == null)
                return NotFound($"No book found with ID {BookId}");
            return Ok(updated);
        }

        [HttpDelete("delete/{Bookid}")]
        public async Task<IActionResult> DeleteBookAsync(int Bookid)
        {
            await _bookService.DeleteBookAsync(Bookid);
            return Ok($"Book with ID {Bookid} deleted successfully.");
        }
    }

}
