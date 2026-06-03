using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RPT1.Dtos;
using RPT1.Models;
using RPT1.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;

namespace RPT1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService projectService;
        public ProjectController(ProjectService projectService)
        {
            this.projectService = projectService;
        }

        [Authorize(Roles = "Admin, Manager")]
        [Route("/GetAllProject")]
        [HttpGet]
        public async Task<ActionResult> GetAllProject()
        {
            return Ok(await projectService.GetAllProject());
        }

        [Authorize]
        [Route("/GetActiveProjects")]
        [HttpGet]
        public async Task<ActionResult> GetActiveProjects()
        {
           return Ok(await projectService.GetActiveProjects());
        }

        [Authorize(Roles="Admin,Manager")]
        [Route("/AddProject")]
        [HttpPost]
        public async Task<ActionResult> AddProject(ProjectAddDto projectAddDto)
        {
            await projectService.AddProject(projectAddDto);
            return Ok("Project Has Added");

        }

        [Authorize(Roles ="Admin,Manager")]
        [Route("/ChangeProject")]
        [HttpPut]
        public async Task<ActionResult> ChangeProject(Guid Id, ProjectAddDto projectAddDto)
        {
            await projectService.ChangeProject( Id,projectAddDto);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [Route("/DeleteProject")]
        [HttpDelete]
        public async Task<ActionResult> DeleteProject(Guid Id)
        {
            await projectService.DeleteProject(Id);
            return Ok("Project has Deleted");
        }

    }

}
