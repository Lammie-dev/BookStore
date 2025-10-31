using BookStoreWepApp.Interfaces.Services;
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
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
           
            _categoryService = categoryService;
        }

        //Create a category
        [HttpPost("create")]
        public async Task<IActionResult> AddCategory([FromBody] CategoryRequest NewCategory)
        {
            if (NewCategory == null) 
                return BadRequest("Category data is required.");
            var Add = await _categoryService.AddCategoryAsync(NewCategory);
            if (Add == null)
                return BadRequest("Category could not be created succefully");
            return CreatedAtAction(nameof(GetCategoryById), new {categoryId = Add.CategoryId }, Add);

           
        }

        //Get by ID
        [HttpGet("{CategoryId:int}")]
        public async Task<IActionResult> GetCategoryById(int CategoryId)
        {
            var byId = await _categoryService.GetCategoryByIdAsync(CategoryId);
            if (byId == null)
                return NotFound($"No Author found with the ID {CategoryId}");
            return Ok(byId);
        }


        //Get all category
        [HttpGet("getallCategory")]
        public async Task<IActionResult> GetAllCategory()
        {
            var All = await _categoryService.GetAllCategoryAsync();
            return Ok(All);
        }

        //Get books with same category
        [HttpGet("getAllCategoryBooks/{CategoryId}")]
        public async Task<IActionResult> GetBooksWithCategory(int CategoryId)
        {
            var books = await _categoryService.GetBooksWithCategoryAsync(CategoryId);
            if (books == null)
                return NotFound($"Books under the category ID {CategoryId} could not be found");
            return Ok(books);
        }

        //Update category
        [HttpPut("updateCategory/{CategoryId}")]
        public async Task<IActionResult> UpdateCategory(int CategoryId, [FromBody] CategoryRequest UpdateCategory)
        {
            if (UpdateCategory == null)
                return BadRequest("Category information is required.");
            var Updated = await _categoryService.UpdateCategoryAsync(CategoryId, UpdateCategory);
            if (Updated == null)
                return NotFound($"Category with the ID {CategoryId} not found");
            return Ok(Updated);
        }

        //Delete category
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteCategory(int CategoryId)
        {
             await _categoryService.DeleteCategoryAsync(CategoryId);
            return Ok($"Category with ID {CategoryId} has been deleted successfully.");
        }
    }
}
