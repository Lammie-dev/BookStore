using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels
{
    public class OrderItemModel
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public OrderModel Order {  get; set; }
        public int BookId { get; set; }
        public BookTableModel Book { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string SubTotal { get; set; }

    }
}
