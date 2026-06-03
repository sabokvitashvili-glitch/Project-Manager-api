using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RPT1.Models;

namespace RPT1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly Rpts1Context context;
        public PermissionController(Rpts1Context context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin")]
        [Route("/GetAllPermissions")]
        [HttpGet]
        public async Task<ActionResult> GetAllPermissions()
        {
            if (context.Permissions == null) 
            {
                return BadRequest("Unauthorized User...");
            }

            return Ok (context.Permissions);
        }

    }
}
