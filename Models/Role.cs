namespace AddressBookApi.Models
{
    public class Role
    {
        public int id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        //Navigation Property
        public List<User>? User { get; set; }
    }
}
