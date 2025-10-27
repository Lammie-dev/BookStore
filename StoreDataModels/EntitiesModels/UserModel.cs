using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.AspNetCore.Identity;

namespace BookStoreWepApp
{
    public class UserModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public RoleManagers Role {  get; set; }
        public string Password { get; set; }

        public CartModel Cart { get; set; }
        public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();

    }
}
