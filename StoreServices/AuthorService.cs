using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.Interfaces.Services;
using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using PracticeWebApp.DataBase;
using System.Security.Cryptography.X509Certificates;

namespace BookStoreWepApp.StoreServices
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IBookRepository _bookRepository;
      


        public AuthorService(IAuthorRepository authorRepository, IBookRepository bookRepository)
        { 
            _authorRepository = authorRepository;
           _bookRepository = bookRepository;
           
        }

        //Get all author books
        public async Task<IEnumerable<BookResponse>> GetBooksWithAuthorAsync(int AuthorId)
        {
            var Book = await _authorRepository.GetAuthorBooksAsync(AuthorId);
            if (Book == null) 
                return Enumerable.Empty<BookResponse>();

            return Book.Books.Select(b => new BookResponse
            {
               AuthorId = b.AuthorId,
               AuthorName = $"{b.Author.FirstName} {b.Author.LastName}",
               BookId = b.BookId,
              Title = b.Title,
              CategoryId = b.CategoryId,
              PublishedYear = b.PublishedYear,
              ISBN = b.ISBN,
              Price = b.Price,
               
            });

        }
        //Get all AUTHOR
        public async Task<IEnumerable<AuthorResponse>> GetAllAuthorsAsync()
        {
            var AllAuthor = await _authorRepository.GetAllAsync();
            return AllAuthor.Select(a => new AuthorResponse
            {
                AuthorId = a.AuthorId,
                FullName = $"{a.FirstName} {a.LastName}",
                Biography = a.Biography,
                Email = a.Email,
                ImageUrl = a.ImageUrl
            }).ToList();
        }

        //Get AUTHOR BY ID
        public async Task<AuthorResponse> GetAuthorByIdAsync(int AuthorId)
        {
            var ById = await _authorRepository.AuthorByIdAsync(AuthorId);
            if (ById == null)
                return null;
            return new AuthorResponse
            {
                AuthorId = ById.AuthorId,
                FullName = $"{ById.FirstName} {ById.LastName}",
                Biography = ById.Biography,
                Email = ById.Email,
                ImageUrl = ById.ImageUrl
            };

        }
        //ADD NEW AUTHOR
        public async Task<AuthorResponse> AddNewAuthorAsync(AuthorRequest NewAuthor)
        {
            //check if author exist
            var AuthorExist = await _authorRepository.ExistByNameAsync(NewAuthor.FirstName, NewAuthor.LastName);
            if (AuthorExist)
                return null;

            //hence create a new one
                var newAuthor= new AuthorModel
                {
                    
                    FirstName = NewAuthor.FirstName,
                    LastName = NewAuthor.LastName,
                    Biography = NewAuthor.Biography,
                    Email = NewAuthor.Email,
                    DateOfBirth= NewAuthor.DateOfBirth,
                    ImageUrl= NewAuthor.ImageUrl

                };
            

            //save to DB
            var createAuthor = await _authorRepository.AddAsync(newAuthor);
            //RETURN response
            return new AuthorResponse
            {
                AuthorId = createAuthor.AuthorId,
                FullName = $"{createAuthor.FirstName} {createAuthor.LastName}",
                Biography = createAuthor.Biography,
                Email = createAuthor.Email,
                ImageUrl = createAuthor.ImageUrl
            };
      
        }
        //Update Author
        public async Task<AuthorResponse> UpdateAuthorAsync(int AuthorId, AuthorRequest UpdateAuthor)
        {
var UpdatedAuthor = await _authorRepository.AuthorByIdAsync(AuthorId);
            if (UpdatedAuthor == null)
                return null;

            UpdatedAuthor.FirstName = UpdateAuthor.FirstName ?? UpdatedAuthor.FirstName;
            UpdatedAuthor.LastName = UpdateAuthor.LastName ?? UpdatedAuthor.LastName;
            UpdatedAuthor.Biography = UpdateAuthor.Biography ?? UpdateAuthor.Biography;
            UpdatedAuthor.DateOfBirth = UpdateAuthor.DateOfBirth ?? UpdatedAuthor.DateOfBirth;
            UpdatedAuthor.ImageUrl = UpdateAuthor.ImageUrl ?? UpdatedAuthor.ImageUrl;

           await _authorRepository.UpdateAsync(UpdatedAuthor);
            return new AuthorResponse
            {
                AuthorId = UpdatedAuthor.AuthorId,
                FullName = $"{UpdatedAuthor.FirstName} {UpdatedAuthor.LastName}",
                Biography = UpdatedAuthor.Biography,
                Email = UpdatedAuthor.Email,
                ImageUrl = UpdatedAuthor.ImageUrl

            };

        }

        //Delete an Author
        public async Task<bool> DeleteAuthorAsync(int AuthorId)
        {
            var author = await _authorRepository.AuthorByIdAsync(AuthorId);
            if (author == null) return false;
            await _authorRepository.DeleteAsync(author);
            return true;
        }
    }

}
