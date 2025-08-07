using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Students.Models;

namespace Students.Controllers
{
    [Route("api/[controller]")] //Route attribute helps to define the route for the controller
    [ApiController] //ApiController attribute helps to create a web API controller
    public class StudentAPIController : ControllerBase //Controller base class help to control request make on studentcontroller
    {
        private readonly MydbContext context;

        public StudentAPIController(MydbContext context)
        {
            this.context = context;
        }   
        

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            var students = await context.Students.ToListAsync();
            if (students == null || !students.Any())
            {
                return NotFound("No students found.");
            }
            return Ok(students);
        }
    }
}
