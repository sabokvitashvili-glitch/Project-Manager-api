using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RPT1.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RPT1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshTokenController : ControllerBase
    {

        private readonly Rpts1Context context;
        public RefreshTokenController(Rpts1Context context)
        {
            this.context = context;
        }
        [HttpPost]
        public async Task<ActionResult> Refresh(Guid refreshToken)
        {
            var token = await context.RefreshTokens
                .Include(r => r.Us)
                .FirstOrDefaultAsync(r => r.RToken == refreshToken);

            if (token == null)
                return Unauthorized("Invalid Refresh Token");

            var claims = new List<Claim>
{
    new Claim("Email", token.Us.Email),
    new Claim(ClaimTypes.Role, token.Us.Role)
};

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("rhurhuhrudhwi9wuudgaljiehruhfurhhurhrurhurhur"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var newToken = new JwtSecurityToken(
                issuer: "TestProject",
                audience: "TestProject",
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: creds
            );

            string jwt = new JwtSecurityTokenHandler().WriteToken(newToken);
            return Ok(jwt);
        }

    }
}
