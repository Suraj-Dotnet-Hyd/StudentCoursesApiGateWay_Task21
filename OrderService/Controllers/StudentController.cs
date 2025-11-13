using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using System.Collections.Specialized;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly HttpClient httpClient;
        public StudentController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient("CourseSerive");
        }
        public static List<Student> students = new List<Student>();

        [HttpGet]
        public List<Student> GetEnrollements()
        {
            return students;
        }
        [HttpPost("{Courseid}")]
        public async Task<IActionResult> Enroll(int Courseid, StudentDto student )
        {
            var response = await httpClient.GetAsync($"/api/Course/GetById/{Courseid}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound("Course is not found ");
            }
            var course = await response.Content.ReadFromJsonAsync<CourseDto>();
            if (course == null)
            {
                return NotFound("Course Not FOund");
               
            }
            Student stud = new Student()
            {
                Id = students.Count + 1,
                CourseId = course.Id,
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                CourseTitle = course.Title
            };
            students.Add(stud);
            return Ok(stud);

        }
    }
}
