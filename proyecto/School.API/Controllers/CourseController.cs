using Microsoft.AspNetCore.Mvc;
using School.Domain.Entities;
using School.Infrastructure.Interfaces;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;

        public CourseController(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _courseRepository.GetAll();
            return Ok(courses);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse(Course course)
        {
            await _courseRepository.Add(course);
            return Ok(course);
        }
    }
}