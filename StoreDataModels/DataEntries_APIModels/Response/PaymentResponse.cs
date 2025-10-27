using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.Response
{
    public class PaymentResponse
    {
        public int PaymentId { get; set; }
        public PaymentModel Payment { get; set; }
        public int OrderId { get; set; }
        public OrderModel Order { get; set; }
        public string Amount { get; set; }
        public string PaymentMethod { get; set; }
        public Guid TransactionId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime DateProcessed { get; set; }
    }
}
