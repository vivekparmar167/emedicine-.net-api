
using emedicine.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Emedicine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles = "Admin,User")]
    public class UsersController : ControllerBase
    {
        #region Fields
        private readonly EmedicineContext _context;
        private readonly IValidator<users> _validator;
        private readonly IConfiguration _configuration;


        #endregion

        #region Constructor
        public UsersController(EmedicineContext context ,IValidator<users> validator, IConfiguration configuration)
        {
            _context = context;
            _validator = validator;
            _configuration = configuration;
        }
        #endregion

        // 🔑 Generate Token with Role & Expiry from appsettings.json
        private string GenerateJwtToken(users user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, user.email),
                new Claim(ClaimTypes.Role, user.type)
            };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ✅ LOGIN API
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] string UserName, string Password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.email == UserName && u.password == Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new { user.id, user.email, user.password, user.type }
            });
        }

        #region Get All
        [HttpGet]
        //[AllowAnonymous]
        public async Task<ActionResult<IEnumerable<users>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }
        #endregion

        #region Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<users>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            return user;
        }
        #endregion

        #region Post
        [HttpPost]
        public async Task<IActionResult> PostUser(CreateUserDto dto)
        {
            var user = new users
            {
                firstname = dto.Firstname,
                lastname = dto.Lastname,
                password = dto.Password,
                email = dto.Email,
                type = dto.Type,
                status = dto.Status,
                createdAt = DateTime.UtcNow,
                updatedAt = DateTime.UtcNow
            };

            var validationResult = await _validator.ValidateAsync(user);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new
                {
                    Property = e.PropertyName,
                    Error = e.ErrorMessage
                }));
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.id }, user);
        }
        #endregion

        #region Put
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.firstname = dto.Firstname;
            user.lastname = dto.Lastname;
            user.password = dto.Password;
            user.email = dto.Email;
            user.type = dto.Type;
            user.status = dto.Status;
            user.updatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion


        #region Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion 
    }
}

