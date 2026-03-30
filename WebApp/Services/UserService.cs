using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.ViewModels;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;

namespace WebApp.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _jwtSecret;

        public UserService(ApplicationDbContext context, string jwtSecret)
        {
            _context = context;
            _jwtSecret = jwtSecret;
        }

        public async Task<User> RegisterUser(UserRegistrationViewModel userRegistrationViewModel)
        {
            // Validate input
            if (userRegistrationViewModel == null || string.IsNullOrEmpty(userRegistrationViewModel.Email) || string.IsNullOrEmpty(userRegistrationViewModel.Password))
            {
                throw new ArgumentException("Email and password are required.");
            }

            // Check if user already exists
            if (await _context.Users.AnyAsync(u => u.Email == userRegistrationViewModel.Email))
            {
                throw new InvalidOperationException("User already exists.");
            }

            var user = new User
            {
                Email = userRegistrationViewModel.Email,
                PasswordHash = HashPassword(userRegistrationViewModel.Password)
                // Add other necessary properties
            };

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("An error occurred while saving the user to the database.", ex);
            }

            return user;
        }

        public async Task<string> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Both email and password must be provided.");
            }

            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (!VerifyPassword(password, user.PasswordHash))
            {
                throw new InvalidOperationException("Invalid password.");
            }

            // Create JWT token
            return GenerateJwtToken(user);
        }

        private string HashPassword(string password) {
            using (var hmac = new HMACSHA512())
            {
                var hashedBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hashedPassword) {
            using (var hmac = new HMACSHA512())
            {
                var hashedInput = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedInput) == hashedPassword;
            }
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
