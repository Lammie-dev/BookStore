namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.Response
{
    public class CartItemResponse
    {
        public string CartItemId { get; set; }
        public string BookId { get; set; }
        public string BookTitle { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string SubTotal { get; set; }
        public string ImageUrl { get; set; }
    }
}
