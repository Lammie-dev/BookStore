using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.Response
{
    public class OrderItemResponse
    {
        public int OrderItemId { get; set; }
        public OrderItemModel OrderItem { get; set; }
        public int BookId { get; set; }
        public BookTableModel Books {  get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string SubTotal { get; set; }

    }
}
