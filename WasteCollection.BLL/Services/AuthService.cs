using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;

namespace WasteCollection.BLL.Services
{
    public class AuthService : IAuhtService
    {
        private readonly PasswordHasher<User> _passwordHasher;

        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Vendor> _vendorRepository;
        private readonly IConfiguration _configuration;

        public AuthService(
            IGenericRepository<User> userRepository,
            IGenericRepository<Vendor> vendorRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _vendorRepository = vendorRepository;
            _passwordHasher = new PasswordHasher<User>();
            _configuration = configuration;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var existingUser = await _userRepository.Query()
                .FirstOrDefaultAsync(x => x.Email == registerDTO.Email);

            if (existingUser != null)
            {
                throw new Exception("Email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = registerDTO.Name,
                Email = registerDTO.Email,
                Role = registerDTO.Role
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, registerDTO.Password);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            // ---- Vendor auto-creation section ----
            if (registerDTO.Role == "VendorAdmin")
            {
                if (string.IsNullOrWhiteSpace(registerDTO.OperatingArea))
                    throw new Exception("OperatingArea is required for VendorAdmin registration");

                var vendor = new Vendor
                {
                    Id = Guid.NewGuid(),
                    Name = registerDTO.Name,
                    OperatingArea = registerDTO.OperatingArea,
                    Userid = user.Id
                };

                await _vendorRepository.AddAsync(vendor);
                await _vendorRepository.SaveChangesAsync();
            }
            // ---- end Vendor auto-creation section ----

            return new AuthResponseDTO
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = GenerateJwtToken(user),
                Expiration = DateTime.UtcNow
            };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            var user = await _userRepository.Query()
                .FirstOrDefaultAsync(x => x.Email == loginDTO.Email);

            if (user == null)
            {
                throw new Exception("Invalid Email or Password");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginDTO.Password
                );

            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid Email or Password");
            }

            return new AuthResponseDTO
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = GenerateJwtToken(user),
                Expiration = DateTime.UtcNow
            };
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim (ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["JWT:Key"]
                )
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(
                        _configuration["JWT:DurationInMinutes"]
                    )),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}