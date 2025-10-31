using BookStoreWepApp.Interfaces.Services;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreServices;
using Microsoft.AspNetCore.Mvc;
using PracticeWebApp.DataBase;

namespace BookStoreWepApp.StoreControllers
{
    [ApiController]
    [Route("api/author")]

    public class AuthorController : ControllerBase
    {
private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService)
        {
            if (authorService == null)
                throw new InvalidOperationException("AuthorService is not initialized.");

            _authorService = authorService;
        }

        //Add author
        [HttpPost("create")]
        public async Task<IActionResult> AddNewAuthorAsync([FromBody] AuthorRequest NewAuthor)
        {
            if (NewAuthor == null)
                return BadRequest("Author data is required.");

            var createdAuthor = await _authorService.AddNewAuthorAsync(NewAuthor);

            if (createdAuthor == null)
                return BadRequest("Author could not be created successfully.");

            return CreatedAtAction(nameof(AuthorById), new { AuthorId = createdAuthor.AuthorId }, createdAuthor);
        }

        //Get author by ID
        [HttpGet("{AuthorId:int}")]
        public async Task<IActionResult> AuthorById(int AuthorId)
        {
            var author = await _authorService.GetAuthorByIdAsync(AuthorId);
            if (author== null)
                return NotFound($"No Author found with the ID {AuthorId}");
            return Ok(author);
        }

        //Get all
        [HttpGet("allAuthor")]
        public async Task<IActionResult> GetAllAuthors()
        {
            var allAuthor = await _authorService.GetAllAuthorsAsync();
            return Ok(allAuthor);
        }

        //Get all books under author
        [HttpGet("authorBooks")]
        public async Task<IActionResult> GetBooksWithAuthor(int AuthorId)
        {
           var allBook = await _authorService.GetBooksWithAuthorAsync(AuthorId);
            return Ok(allBook);
        }
        //Update Author
        [HttpPut("updateAuthor/{AuthorId}")]
        public async Task<IActionResult> UpdateAuthor( int AuthorId, [FromBody] AuthorRequest UpdateAuthor)
        {
            if (UpdateAuthor == null)
                return BadRequest("Author data is required.");
            var Update = await _authorService.UpdateAuthorAsync(AuthorId, UpdateAuthor);
            if (Update == null)
            return NotFound($"Author with ID {AuthorId} can not be found");
            return Ok(Update);
        }

        //Delete
        [HttpDelete("deleteAuthor/{AuthorId}")]
        public async Task<IActionResult> DeleteAuthor(int AuthorId)
        {
            await _authorService.DeleteAuthorAsync(AuthorId);
            return Ok($"Author with ID {AuthorId} successfully deleted");
        }
    }
}
