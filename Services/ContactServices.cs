using AddressBookApi.Data;
using AddressBookApi.DTOs;
using AddressBookApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AddressBookApi.Services
{
    public class ContactServices : IContactServices
    {
        public readonly ApplicationDbContext dbContext;
        public ContactServices(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ContactDto>> GetAllContacts()
        {
            var contact = await dbContext.Contacts.ToListAsync();
            var contactdto = contact.Select(c => new ContactDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Address = c.Address
            }).ToList();

            return contactdto;

        }


        public async Task<ContactDto> GetContactById(int id)
        {
            var contact =await dbContext.Contacts.FirstOrDefaultAsync(contact => contact.Id == id);
            if (contact == null)
                return null;

            return new ContactDto
            {
                Id = contact.Id,
                FirstName=contact.FirstName,
                LastName=contact.LastName,
                PhoneNumber=contact.PhoneNumber,
                Address=contact.Address
            };
           
        }


        public async Task<ContactDto> CreateContact(ContactDto newcontact)
        {
            var contact = new Contact
            {
                FirstName = newcontact.FirstName,
                LastName = newcontact.LastName,
                PhoneNumber = newcontact.PhoneNumber,
                Address = newcontact.Address
            };
            dbContext.Contacts.Add(contact);
            await dbContext.SaveChangesAsync();

            return new ContactDto
            {
                
                FirstName=newcontact.FirstName,
                LastName=newcontact.LastName,
                PhoneNumber=newcontact.PhoneNumber,
                Address=newcontact.Address
            };
        }


        public async Task<ContactDto> UpdateContact(ContactDto UpdatedContact)
        {

            var contact =await dbContext.Contacts.FirstOrDefaultAsync(contact => contact.Id == UpdatedContact.Id);
            if (contact == null)
            {
                return null;
            }
            contact.FirstName = UpdatedContact.FirstName;
            contact.LastName = UpdatedContact.LastName;
            contact.PhoneNumber = UpdatedContact.PhoneNumber;
            contact.Address = UpdatedContact.Address;

            await dbContext.SaveChangesAsync();
            return new ContactDto
            {
                Id=UpdatedContact.Id,
                FirstName=UpdatedContact.FirstName,
                LastName=UpdatedContact.LastName,
                PhoneNumber=UpdatedContact.PhoneNumber,
                Address=UpdatedContact.Address
            };
        }

        public async Task<bool> DeleteContact(int id)
        {
            var contact =await dbContext.Contacts.FirstOrDefaultAsync(contact => contact.Id == id);
            if (contact == null || contact.Id != id)
            {
                return false;
            }
            dbContext.Contacts.Remove(contact);
            await dbContext.SaveChangesAsync();
            return true;

        }

        public List<ContactDto> ContactByCity(string city)
        {
            throw new NotImplementedException();
        }

       
    }
}
