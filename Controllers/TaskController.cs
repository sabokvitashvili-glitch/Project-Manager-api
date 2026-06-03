using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPT1.Dtos;
using RPT1.Models;
using RPT1.Services;
using System.Threading.Tasks;

namespace RPT1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly TaskService taskService;
        public TaskController(TaskService taskService)
        {
            this.taskService = taskService;
        }
        [Authorize(Roles = "Admin,Manager")]
        [Route("/AllTask")]
        [HttpGet]
        public async Task<ActionResult> GetAllTask()
        {
            return Ok(await taskService.GetAllTask());
        }


        [Authorize]
        [Route("/ActiveTasks")]
        [HttpGet]
        public async Task<ActionResult> GetActiveTask()
        {
            return Ok(await taskService.GetActiveTask());
        }



        [Authorize(Roles = "Admin,Manager,CoWorker")]
        [Route("/AddTask")]
        [HttpPost]
        public async Task<ActionResult> AddTask(TaskAddDto taskAddDto)
        {
            
            return Ok(await taskService.AddTask(taskAddDto));

        }


        [Authorize(Roles = "Admin,Manager")]
        [Route("/TaskStatus")]
        [HttpPut]
        public async Task<ActionResult> StatusChange(Guid Id, TaskAddDto taskAddDto)
        {

            return Ok(await taskService.StatusChange(Id, taskAddDto));
        }

        [Authorize(Roles = "Admin,Manager")]
        [Route("/DeleteTask")]
        [HttpDelete]
        public async Task<ActionResult> DeleteTask(Guid Id)
        {
            
           await taskService.DeleteTask(Id);
            return Ok("Task Has Deleted");
        }
    }
}