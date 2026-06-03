using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPT1.Dtos;
using RPT1.Models;

namespace RPT1.Services
{
    public class ProjectService(Rpts1Context context)
    {
        
            private readonly Rpts1Context context = context;
       


        public async Task<object> GetAllProject()
            {
                return (await context.Projects.ToListAsync());
            }

        public async Task<string> GetActiveProjects()
        {
            var status = await context.Projects.Where(x => x.PrStatus == "Active").ToListAsync();
            return ("success");
        }

           
            public async Task<string> AddProject(ProjectAddDto projectAddDto)
            {
                var project = new Project();
                project.PrName = projectAddDto.PrName;
                project.PrDescription = projectAddDto.PrDescription;
                project.PrCDttm = DateTime.Now;
                project.PrStatus = projectAddDto.PrStatus;

                context.Projects.Add(project);
                await context.SaveChangesAsync();
                return ("Project Has Added");

            }

        
            public async Task<string> ChangeProject(Guid Id, ProjectAddDto projectAddDto)
            {
                var projectstatus = await context.Projects.FirstOrDefaultAsync(x => x.Id == Id);
                if (projectstatus == null)
                {
                    return ("Not found");
                }
                projectstatus.PrName = projectAddDto.PrName;
                projectstatus.PrStatus = projectAddDto.PrStatus;
                projectstatus.PrDescription = projectAddDto.PrDescription;
                await context.SaveChangesAsync();
                return "Project has changed";
            }

   
            public async Task<string> DeleteProject(Guid Id)
            {
                var project = await context.Projects.FirstOrDefaultAsync(x => x.Id == Id);
                if (project == null)
                {
                    return "Project Does Not Exist";
                }
                context.Projects.Remove(project);
                await context.SaveChangesAsync();
                return "Project has Deleted";
            }

        
    }
}
