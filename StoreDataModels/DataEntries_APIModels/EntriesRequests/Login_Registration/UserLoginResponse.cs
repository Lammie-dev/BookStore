namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests.Login_Registration
{
    public class UserLoginResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public RoleManagers Role { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
