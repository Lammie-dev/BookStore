using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;

namespace BookStoreWepApp.Interfaces.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<BookResponse>> GetBooksWithAuthorAsync(int AuthorId);
        Task<IEnumerable<AuthorResponse>> GetAllAuthorsAsync();

        Task<AuthorResponse> GetAuthorByIdAsync (int AuthorId);
        Task<AuthorResponse> AddNewAuthorAsync(AuthorRequest NewAuthor);
        Task<AuthorResponse> UpdateAuthorAsync(int AuthorId, AuthorRequest UpdateAuthor);
        Task<bool> DeleteAuthorAsync(int AuthorId);

    }
}
