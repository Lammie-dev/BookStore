namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class PaymentModel
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public OrderModel Order { get; set; }
        public string Amount { get; set; }
        public string PaymentMethod { get; set; }
        public Guid TransactionId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime DateProcessed { get; set; }
    }
}
