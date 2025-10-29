using AddressBookApi.DTOs;
using AddressBookApi.Models;

namespace AddressBookApi.Services
{
    public interface IContactServices
    {
        Task<ContactDto> CreateContact(ContactDto newcontact);
        Task<bool> DeleteContact(int id);
        Task<List<ContactDto>> GetAllContacts();
        Task<ContactDto> GetContactById(int id);
        Task<ContactDto> UpdateContact(ContactDto UpdatedContact);
    }
}