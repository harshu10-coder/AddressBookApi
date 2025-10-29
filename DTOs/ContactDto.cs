using System.ComponentModel.DataAnnotations;

namespace AddressBookApi.DTOs
{
    public class ContactDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [StringLength(60)]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [StringLength(60)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [StringLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        [StringLength(100)]
        public string Address { get; set; } = string.Empty;
    }
}
