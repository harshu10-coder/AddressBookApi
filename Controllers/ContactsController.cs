using AddressBookApi.Data;
using AddressBookApi.DTOs;
using AddressBookApi.Models;
using AddressBookApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AddressBookApi.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactServices _contactServices;
        public ContactsController(IContactServices contactServices)
        {
            _contactServices = contactServices;
        }
        
        //Get:api/<ContactsController> 
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllContacts()
        {
            
            var all= await _contactServices.GetAllContacts();
            return Ok(all);
        }
        

        //Get :api/ContactController/5
        [HttpGet("{id}")]
        public async Task<IActionResult> ContactById(int id)
        {
            var contact =await _contactServices.GetContactById(id);
            
            if(contact is null)
            {
                return NotFound($"Contact with ID{id} not found");
            }
            return Ok(contact);
        }

        //post: api/<ContactController>
        [HttpPost]
        public async Task<IActionResult> CreateContact([FromBody] ContactDto newcontact)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (newcontact == null)
                return BadRequest("Invalid contact data");

            var created =await _contactServices.CreateContact(newcontact);
            return Ok(created);
        }

        //Put:api/<contactController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] ContactDto UpdatedContact)
        {

            if (UpdatedContact == null || UpdatedContact.Id != id)
                return BadRequest("Invalid contact data");

            var contact =await _contactServices.UpdateContact(UpdatedContact);
            if (contact == null)
                return NotFound($"Contact with ID {id} not found");

            return Ok(contact);
        }

        //Delete: api/<ContactController/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
           
            var result =await _contactServices.DeleteContact(id);
            if(result==false)
            {
                return BadRequest($"Contact with ID {id} not found");
            }
            
            return Ok("Contact with ID {id} deleted successfully.");

        }

    }
}
