using Assignment_1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: /api/Courses
        [HttpGet]
        public async Task<IActionResult> get()
        {
            var courses = await _context.Courses.ToListAsync();

            if (courses == null || !courses.Any())
            {
                return NotFound();
            }

            return Ok(courses);
        }

        // 2. DELETE: /api/Courses/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();


            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }


        // 3. PUT: /api/Courses/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> put(int id, [FromBody] Course course) 
        {

            if (id != course.Id)
            {
                return BadRequest();
            }

  
            var existingCourse = await _context.Courses.FindAsync(id);
      if (existingCourse == null)
            {
                return NotFound(); // 404
            }

         
            existingCourse.crs_name = course.crs_name;
            existingCourse.crs_desc = course.crs_desc;
            existingCourse.Duration = course.Duration;

        
            await _context.SaveChangesAsync();

       

            return NoContent(); 
        }

        // 4. POST: /api/Courses
        [HttpPost]
        public async Task<IActionResult> post([FromBody] Course course) 
        {

            if (course == null)
            {
                return BadRequest();
            }

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

  
            return CreatedAtAction("getById", new { id = course.Id }, course);
        }

        // 5. GET: /api/Courses/{id}
        [HttpGet("{id}", Name = "getById")]
        public async Task<IActionResult> getById(int id)
        {

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }


        // 6. GET: /api/Courses/ByName/{name}
        [HttpGet("ByName/{name}")]
        public async Task<IActionResult> couseByName(string name)
        {

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.crs_name.ToLower() == name.ToLower());

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }
    }
}