using BookStoreWepApp.StoreDataModels.EntitiesModels;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookStoreWepApp.StoreDataModels
{
    public class BookRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ISBN { get; set; }
        public string PublishedYear { get; set; }
        public string Price { get; set; }
        public string StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string ImageUrl { get; set; }
    }
}
