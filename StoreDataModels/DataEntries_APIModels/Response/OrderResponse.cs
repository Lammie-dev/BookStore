using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.Response
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public UserModel User { get; set; }
        public DateTime OrderDate { get; set; }
        public string TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public string PaymentStatus { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
        public ICollection<OrderItemsRequest> Items { get; set; } = new List<OrderItemsRequest>();
    }
}
