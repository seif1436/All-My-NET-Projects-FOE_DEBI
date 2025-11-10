using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using X.PagedList;
using Assignment2.ViewModels;

namespace Assignment2.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Course/ or /Course/Index
        public async Task<IActionResult> Index()
        {
           
            var courses = await _context.Courses.Include(c => c.Department).ToListAsync();

         
            return View(courses);
        }
        // GET: /Course/Add
        public async Task<IActionResult> Add()
        {
           
            var departments = await _context.Departments.ToListAsync();

            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            }).ToList();

            return View();
        }
        // POST: /Course/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Course course)
        {
           
            if (ModelState.IsValid)
            {
                await _context.Courses.AddAsync(course);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index"); 
            }

         
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            }).ToList();

         
            return View(course);
        }
        // GET: /Course/Edit/1
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            }).ToList();

            return View(course);
        }
        // POST: /Course/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Courses.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                  
                }
                return RedirectToAction("Index");
            }

        
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            }).ToList();

            return View(course);
        }
        // GET: /Course/Delete/1
        public async Task<IActionResult> Delete(int id)
        {
      
            var course = await _context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
        // POST: /Course/Delete
        [HttpPost, ActionName("Delete")] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        // GET: /Course/GetCourseResult?studentId=1&courseId=2
        public async Task<IActionResult> GetCourseResult(int studentId, int courseId)
        {
           
            var result = await _context.StuCrsRes
                .Include(scr => scr.Student) 
                .Include(scr => scr.Course) 
                .FirstOrDefaultAsync(scr => scr.StudentId == studentId && scr.CourseId == courseId);

            if (result == null)
            {
               
                return NotFound($"No result found for Student ID {studentId} in Course ID {courseId}.");
            }

            bool passed = (result.State >= result.Course.MinDegree);

        
            var viewModel = new CourseResultViewModel
            {
                StudentName = result.Student.Name,
                CourseName = result.Course.Name,
                Grade = result.State,

           
                ResultColorClass = passed ? "text-success" : "text-danger"
            };

            return View(viewModel);
        }
    }
}