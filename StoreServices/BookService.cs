using BookStoreWepApp.Interfaces.Repositories;
using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.Interfaces.Services;
using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using BookStoreWepApp.StoreRepositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PracticeWebApp.DataBase;
using System.Net;

namespace PracticeWebApp
{
    //Dependency Injection
    public class BookService : IBookService
    {
        private readonly IBookRepository bookRepository; //access to the database layer
        private readonly IAuthorRepository authorRepository; //for validation
        private readonly ICategoryRepository categoryRepository; //for validation

        //Constructor
        public BookService (
            ApplicationDbContext context,
            IBookRepository booksRepository,
            IAuthorRepository authorsRepository,
            ICategoryRepository categorysRepository
            )
        {
            bookRepository = booksRepository;
            authorRepository = authorsRepository;
            categoryRepository = categorysRepository;
        }

        //Get all books
        public async Task<IEnumerable<BookResponse>> GetAllBooksAsync()
        {
            var Book = await bookRepository.GetAllAsync();
            return Book.Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Description = b.Description,
                ISBN = b.ISBN,
                PublishedYear = b.PublishedYear,
                Price = b.Price,
                StockQuantity = b.StockQuantity,
                AuthorName = b.Author != null ? $"{b.Author.FirstName} {b.Author.LastName}" : "Unknown Author.",
                CategoryName = b.Category?.CategoryName ?? "Unknown Category.",
                ImageUrl = b.ImageUrl
            }).ToList();
        }

        //By ID
        public async Task<BookResponse> GetBookByIdAsync(int BookId)
        {
            var Book = await bookRepository.GetByIdAsync(BookId);
            if (Book == null)
                return null;
            return new BookResponse
            {
                BookId = Book.BookId,
                Title = Book.Title,
                Description = Book.Description,
                PublishedYear = Book.PublishedYear,
                Price = Book.Price,
                StockQuantity = Book.StockQuantity,
                AuthorName = Book.Author != null ? $"{Book.Author.FirstName} {Book.Author.LastName}" : "Unknown Author.",
                CategoryName = Book.Category?.CategoryName ?? "Unknown Category.",
                ImageUrl = Book.ImageUrl
              

            };
        }

        //Add new book
        public async Task<BookResponse> AddBookAsync(BookRequest CreateBook)
        {
        var AuthorExist = await authorRepository.ExistAsync(CreateBook.AuthorId);
        var CategoryExist = await categoryRepository.ExistAsync(CreateBook.CategoryId);
            if (!AuthorExist || !CategoryExist)
                return null;
            var NewBook = new BookTableModel
            {
                Title = CreateBook.Title,
                Description = CreateBook.Description,
                PublishedYear = CreateBook.PublishedYear,
                Price = CreateBook.Price,
                ISBN = CreateBook.ISBN,
                StockQuantity = CreateBook.StockQuantity,
                CategoryId = CreateBook.CategoryId,
                AuthorId = CreateBook.AuthorId,
                ImageUrl = CreateBook.ImageUrl
            };
            
                var Create = await bookRepository.AddAsync(NewBook);

            //this is to reload with navigation properties, and to connect with the real categoryID
            var createdBook = await bookRepository.GetByIdAsync(Create.BookId);

            return new BookResponse
                {
                    BookId = createdBook.BookId,
                    Title = createdBook.Title,
                    Description = createdBook.Description,
                    PublishedYear = createdBook.PublishedYear,
                    Price = createdBook.Price,
                    StockQuantity = createdBook.StockQuantity,
                    AuthorName = $"{createdBook.Author.FirstName} {createdBook.Author.LastName}",
                    CategoryName = createdBook.Category?.CategoryName,
                    ImageUrl = createdBook.ImageUrl
                };
            }
        
            //Update existing books
            public async Task<BookResponse> UpdateBooksAsync(int BookId, BookRequest updateBook )
        {
            var updatedBook = await bookRepository.GetByIdAsync(BookId);
            if (updatedBook == null)
                return null;

            updatedBook.Title = updateBook.Title;
            updatedBook.Description = updateBook.Description;
            updatedBook.ISBN = updateBook.ISBN;
            updatedBook.PublishedYear = updateBook.PublishedYear;
            updatedBook.Price = updateBook.Price;
            updatedBook.StockQuantity = updateBook.StockQuantity;
            updatedBook.AuthorId = updateBook.AuthorId;
            updatedBook.ImageUrl = updateBook.ImageUrl;
            
            await bookRepository.UpdateAsync(updatedBook);
            return new BookResponse
            {
                BookId = updatedBook.BookId,
                Title = updatedBook.Title,
                Description = updatedBook.Description,
                ISBN = updatedBook.ISBN,
                PublishedYear = updatedBook.PublishedYear,
                Price = updatedBook.Price,
                StockQuantity = updatedBook.StockQuantity,
                AuthorId = updatedBook.Author.AuthorId,
                CategoryName = updatedBook.Category.CategoryName,
                ImageUrl= updatedBook.ImageUrl
            };
        }

        //Delete a book
        public async Task<bool> DeleteBookAsync(int BookId)
        {
            var books = await bookRepository.GetByIdAsync(BookId);
            if (books == null) return false;
            await bookRepository.DeleteAsync(books);
            return true;
        }
        
        //Get book by Author
        public async Task<IEnumerable<BookResponse>> GetBookByAuthorAsync(int AuthorId)
        {
            var getBooks = await bookRepository.GetBookByAuthorAsync(AuthorId);
            return getBooks.Select(getBooks => new BookResponse
            {
             BookId = getBooks.BookId,
             Title = getBooks.Title,
             Description = getBooks.Description,
             PublishedYear = getBooks.PublishedYear,
             Price = getBooks.Price,
             StockQuantity = getBooks.StockQuantity,
             CategoryId = getBooks.Category.CategoryId,
             AuthorId = getBooks.Author.AuthorId
            }).ToList();
        }

        //Get book by category
        public async Task<IEnumerable<BookResponse>> GetBookByCategoryAsync(int CategoryId)
        {
            var GetCategory = await bookRepository.GetBookByCategoryAsync(CategoryId);
            return GetCategory.Select(getBooks => new BookResponse
            {
                BookId = getBooks.BookId,
                Title = getBooks.Title,
                Description = getBooks.Description,
                PublishedYear = getBooks.PublishedYear,
                Price = getBooks.Price,
                StockQuantity = getBooks.StockQuantity,
                CategoryId = getBooks.Category.CategoryId,
                AuthorId = getBooks.Author.AuthorId
            });
        }



    }
}
