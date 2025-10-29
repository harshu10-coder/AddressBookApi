using AddressBookApi.DTOs;
using AddressBookApi.Models;

namespace AddressBookApi.Services
{
    public class BetterContactServices : IContactServices
    {
        public async Task<ContactDto> CreateContact(ContactDto newcontact)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteContact(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ContactDto>> GetAllContacts()
        {
            throw new NotImplementedException();
        }

        public async Task<ContactDto> GetContactById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ContactDto> UpdateContact(ContactDto UpdatedContact)
        {
            throw new NotImplementedException();
        }
    }
}
