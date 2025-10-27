using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreServices;
using Microsoft.AspNetCore.Mvc;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;

namespace BookStoreWepApp.StoreControllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService categoryService;
        public CategoryController(CategoryService _categoryService)
        {
            categoryService = _categoryService;
        }

        //Create a category
        [HttpPost("create")]
        public async Task<IActionResult> AddCategory([FromBody] CategoryRequest NewCategory)
        {
            var Add = await categoryService.AddCategoryAsync(NewCategory);
            if (Add == null)
                return BadRequest("Category information is required");
           
            return CreatedAtAction(nameof(GetCategoryById), new {categoryId = Add.CategoryId }, Add);

           
        }

        //Get by ID
        [HttpGet("{categoryId}")]
        public async Task<IActionResult> GetCategoryById(int CategoryId)
        {
            var byId = await categoryService.GetCategoryByIdAsync(CategoryId);
            if (byId == null)
                return NotFound($"No Author found with the ID {CategoryId}");
            return Ok(byId);
        }


        //Get all category
        [HttpGet("getallCategory")]
        public async Task<IActionResult> GetAllCategory()
        {
            var All = await categoryService.GetAllCategoryAsync();
            return Ok(All);
        }

        //Get books with same category
        [HttpGet("getAllCategoryBooks/{categoryId}")]
        public async Task<IActionResult> GetBooksWithCategory(int CategoryId)
        {
            var books = await categoryService.GetBooksWithCategoryAsync(CategoryId);
            return Ok(books);
        }

        //Update category
        [HttpPut("updateCategory/{categoryId}")]
        public async Task<IActionResult> UpdateCategory(int CategoryId, [FromBody] CategoryRequest UpdateCategory)
        {
            if (UpdateCategory == null)
                return BadRequest("Category information is required.");
            var Updated = await categoryService.UpdateCategoryAsync(CategoryId, UpdateCategory);
            if (Updated == null)
                return NotFound($"Category with the ID {CategoryId} not found");
            return Ok(Updated);
        }

        //Delete category
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteCategory(int CategoryId)
        {
             await categoryService.DeleteCategoryAsync(CategoryId);
            return Ok($"Category with ID{CategoryId} has been deleted successfully.");
        }
    }
}
