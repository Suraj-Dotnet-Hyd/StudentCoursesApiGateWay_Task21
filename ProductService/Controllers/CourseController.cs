using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Models;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        public static List<Courses> courses = new List<Courses>()
        {
            new Courses() { Id = 101, Title="C-Sharp", Instructor="Samith reddy", Credits=3 },
            new Courses() { Id = 102, Title="JAVA", Instructor="Akhilesh", Credits=4 },
            new Courses() { Id = 103, Title="Python", Instructor="Praveen", Credits=2 }
        };

        [HttpGet("GetAll")]
        public List<Courses> GetAll()
        {
            return courses;
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);
            if (course==null)
            {
                return NotFound("Course Not found");
            }
            return Ok(courses.FirstOrDefault(x => x.Id == id));
        }
        [HttpPost]
        public IActionResult AddCourse(Courses course)
        {
            if (courses.Any(x => x.Id == course.Id))
            {
                return BadRequest("Course id is aleady exsited try another id");
            }
            courses.Add(course);
            return Ok(course);
        }
       

    }
}
