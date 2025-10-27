using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace BookStoreWepApp.StoreDataModels
{
    public class BookResponse
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PublishedYear { get; set; }
        public string ISBN { get; set; }
        public string Price { get; set; }
        public string StockQuantity { get; set; }
        public string AuthorName { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }
    }
}
