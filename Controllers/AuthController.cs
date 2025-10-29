using AddressBookApi.Data;
using AddressBookApi.DTOs;
using AddressBookApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AddressBookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext db;
        private readonly IConfiguration _config;
        public AuthController(ApplicationDbContext db,IConfiguration config)
        {
            this.db = db;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser = await db.Users.FirstOrDefaultAsync(u=>u.Username==dto.Username);
            if (existingUser != null)
                return BadRequest("UserName Already Exist");

            var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleName == dto.RoleName);
            if (role == null)
                return BadRequest("Role name invalid");

            var newUser = new User
            {
                Username = dto.Username,
                Password=dto.Password,
                RoleId=role.id
            };

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            return Ok("User Registered Successfull");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == dto.Username && u.Password == dto.Password);

            if (user == null)
                return Unauthorized("Invalid Username and Password");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role.RoleName)
    };

            
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            
            

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims:claims,
                expires:DateTime.Now.AddHours(2),
                signingCredentials:cred
                );
            var tokenstring = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                Token = tokenstring,
                Message = $"Welcome {user.Username}",
                role = user.Role.RoleName
            });


            //var claimsIdentity = new ClaimsIdentity(claims, "Cookies");

            //await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity));

            //ye line add karo
            //HttpContext.Session.SetString("Role", user.Role.RoleName);

            return Ok($"Welcome {user.Username},Role {user.Role.RoleName}");

        }

        [HttpPost("logout")]
        public async Task<IActionResult> logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            HttpContext.Session.Clear();
            return Ok("Logged out successfully");
        }

    }
}
