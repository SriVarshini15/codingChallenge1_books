using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookApi.Data;
using BookApi.DTOs.UserDTOs;
using BookApi.Exceptions;
using BookApi.Models;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BookApi.Services
{

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            bool usernameExists = await _context.Users
            .AnyAsync(x => x.Username == dto.Username);

            if (usernameExists)
                throw new BadRequestException("Username already exists.");

            bool emailExists = await _context.Users
                .AnyAsync(x => x.Email == dto.Email);

            if (emailExists)
                throw new BadRequestException("Email already exists.");


            var role = await _context.Roles
                .FindAsync(dto.RoleId);

            if (role is null)
                throw new BadRequestException("Invalid role.");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = dto.RoleId
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {

            var user = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user is null)
                throw new UnauthorizedException("Invalid credentials.");

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);

            if (!validPassword)
                throw new UnauthorizedException("Invalid credentials.");

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier,
                user.UserId.ToString()),

            new(ClaimTypes.Name,
                user.Username),

            new(ClaimTypes.Role,
                user.Role.RoleName)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return new LoginResponseDto(tokenString);
        }
    }
}