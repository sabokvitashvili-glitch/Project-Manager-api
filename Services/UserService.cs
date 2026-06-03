using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RPT1.Dtos;
using RPT1.Models;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static RPT1.Services.UserService;

namespace RPT1.Services
{
    public class UserService
    {
        private readonly Rpts1Context context;
        public UserService(Rpts1Context context)
        {
            this.context = context;
        }

        public async Task<string> Registrationn(UserRegisterDto userRegisterDto)
        {
            var RUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == userRegisterDto.Email);
            if (RUser != null)
                return "User Already Existing";

            var user = new User
            {
                Name = userRegisterDto.Name,
                Email = userRegisterDto.Email,
                Password = userRegisterDto.Password,
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var visitorStatus = await context.UserStatuses
                .FirstOrDefaultAsync(s => s.Role == "Visitor");

            var permission = new Permission
            {
                UserId = user.Id,
                StatusId = visitorStatus.Id,
                PcDttm = DateTime.UtcNow
            };
            context.Permissions.Add(permission);
            await context.SaveChangesAsync();
            return "User Has Registered";
        }

        public async Task<object> Login(LoginDto dto)
        {
            var user = context.Users
                .FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);
            if (user == null)
                return "Unauthorized";

            var claims = new List<Claim>
            {
                new Claim("Email", user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("rhurhuhrudhwi9wuudgaljiehruhfurhhurhrurhurhur"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "TestProject",
                audience: "TestProject",
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: creds
            );
            string jwt = new JwtSecurityTokenHandler().WriteToken(token);

            var refreshToken = new RefreshToken
            {
                UsId = user.Id,
                RToken = Guid.NewGuid(),
                RfsDttm = DateTime.UtcNow,
                Expires = 7
            };
            context.RefreshTokens.Add(refreshToken);
            await context.SaveChangesAsync();

            return new { AccessToken = jwt, RefreshToken = refreshToken.RToken };
        }

        public async Task<object> GetAllUsers()
        {
            return await context.Users.ToListAsync();
        }

        public async Task<string> ChangePermission(ChangeUserInfoDto changeUserInfoDto)
        {
            if (!Guid.TryParse(changeUserInfoDto.UserId, out Guid userId))
                return "Invalid User Id";

            var userStatus = await context.Users.FindAsync(userId);
            if (userStatus == null)
                return "UserStatus not found";

            userStatus.Role = changeUserInfoDto.Role;
            await context.SaveChangesAsync();
            return "User Status Has Updated";
        }
        public async Task<string> DeleteUser(Guid Id)
        {
            var user = await context.Users.FirstOrDefaultAsync(x=> x.Id==Id);
            if (user == null)
            {
                return "User not found";
            }

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return "User Deleted Successfully";
        }
    }
}

