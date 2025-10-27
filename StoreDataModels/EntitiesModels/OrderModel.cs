namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class OrderModel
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

        public DateTime ShippingDate { get; set; }

        public ICollection<OrderItemModel> OrderItems { get; set; }
        public PaymentModel Payment { get; set; }



    }
}
