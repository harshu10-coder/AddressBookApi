namespace AddressBookApi.Models
{
    public class User
    {
        public int id { get; set; }
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; } //Foreign key for roles

        public Role? Role { get; set; }
    }
}
