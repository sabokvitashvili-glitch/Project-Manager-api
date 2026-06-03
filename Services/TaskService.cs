using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using RPT1.Dtos;
using RPT1.Models;

namespace RPT1.Services
{
    public class TaskService
    {        
            private readonly Rpts1Context context;
            public TaskService(Rpts1Context context)
            {
                this.context = context;
            }

      
            public async Task<object> GetAllTask()
            {
                return (context.Tasks);
            }


            public async Task<object> GetActiveTask()
            {
                return (await context.Tasks.Where(x => x.TskStatus == "Active").ToListAsync());
            }



            public async Task<object> AddTask(TaskAddDto taskAddDto)
            {
                var task = new Models.Task
                {
                    TskName = taskAddDto.TskName,
                    TskStatus = taskAddDto.TskStatus,
                    Comment = taskAddDto.Comment
                };

                context.Tasks.Add(task);
                await context.SaveChangesAsync();
                return ("Task Added");

            }


            public async Task<object> StatusChange(Guid Id, TaskAddDto taskAddDto)
            {
                var Task = await context.Tasks.FirstOrDefaultAsync(x => x.Id == Id);
                if (Task == null)
                {
                    return ("Task Not Found");
                }
                Task.TskStatus = taskAddDto.TskStatus;
                Task.Comment = taskAddDto.Comment;
                Task.TskName = taskAddDto.TskName;
                await context.SaveChangesAsync();
                return ("Task Status Changed");
            }

          
            public async Task<object> DeleteTask(Guid Id)
            {
                var task = await context.Tasks.FirstOrDefaultAsync(x => x.Id == Id);
                if (task == null)
                {
                    return ("task not found");
                }
                context.Tasks.Remove(task);
                await context.SaveChangesAsync();
                return ("Task Has Deleted");
            }

      
    }
}
