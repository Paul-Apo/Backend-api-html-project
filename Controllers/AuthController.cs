using api.Data;
using api.DTOs;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        /*
         * POST: api/auth/signup
         * Expected JSON Body:
         * {
         *   "fullName": "John Doe",
         *   "email": "john@example.com",
         *   "password": "mySecurePassword123"
         * }
         */
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if user already exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return BadRequest(new { message = "Email is already in use." });
            }

            // Hash the password using BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                SignupDate = DateTime.Now
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { message = "User registered successfully." });
        }

        /*
         * POST: api/auth/login
         * Expected JSON Body:
         * {
         *   "email": "john@example.com",
         *   "password": "mySecurePassword123"
         * }
         */
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Find the user by email
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Verify password
            bool verified = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!verified)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Return a success JSON object with the user ID (Simple auth for student project)
            return Ok(new 
            { 
                message = "Login successful.",
                userId = user.UserID,
                fullName = user.FullName
            });
        }
    }
}
