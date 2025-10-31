using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.Interfaces.Repostories
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<AuthorModel>> GetAllAsync();
        Task<AuthorModel> GetAuthorBooksAsync(int AuthorId);
        Task<AuthorModel> AuthorByIdAsync(int AuthorId);
        Task<AuthorModel> AddAsync(AuthorModel NewAuthor);
        Task UpdateAsync(AuthorModel UpdateAuthor);
        Task DeleteAsync(AuthorModel AuthorId);
        Task<bool> ExistAsync (int AuthorId);
        Task<bool> ExistByNameAsync(string firstName, string lastName);
    }
}
