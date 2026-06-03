using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RPT1.Dtos;
using RPT1.Models;
using RPT1.Services;
using System.Diagnostics.Eventing.Reader;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RPT1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService userService;
    
        public UserController(UserService userService)
        {
            this.userService = userService;
        }
        [Route("/User Register")]
        [HttpPost]
        public async Task<ActionResult> Registration(UserRegisterDto userRegisterDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            string result = await userService.Registrationn(userRegisterDto);
            return Ok(result);
        }    

        [Route("/User Login")]
        [HttpPost]
        public async Task<ActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await userService.Login(dto);
            return Ok(result);
        }
        [Authorize(Roles = "Admin,Manager")]
        [Route("/GetAllUsers")]
        [HttpGet]
        public async Task<ActionResult> GetAllUsers()
        {
            var result = await userService.GetAllUsers();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [Route("/ChangeUserStatus")]
        [HttpPost]
        public async Task<ActionResult> ChangePermission(ChangeUserInfoDto changeUserInfoDto)
        {
            
            await userService.ChangePermission(changeUserInfoDto);

            return Ok("User Status Has Updated");
        }
        [Authorize(Roles ="Admin")]
        [Route("/DeleteUser")]
        [HttpDelete]
        public async Task<ActionResult> DeleteUser(Guid Id)
        {
            await userService.DeleteUser(Id);
            return Ok("User Has Deleted");
        }
    }
}    
