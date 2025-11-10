using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Assignment2.ViewModels; 

namespace Assignment2.Controllers
{
    public class DepartmentController : Controller
    {

        private readonly ApplicationDbContext _context;


        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ShowAll()
        {

            var departments = await _context.Departments.ToListAsync();


            return View(departments);
        }

        public async Task<IActionResult> ShowDetails(int id)
        {

            var department = await _context.Departments
                .Include(d => d.Students)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        public IActionResult Add()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Department department)
        {

            if (ModelState.IsValid)
            {

                await _context.Departments.AddAsync(department);


                await _context.SaveChangesAsync();


                return RedirectToAction("ShowAll");
            }


            return View(department);
        }

        public async Task<IActionResult> StudentReport(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Students)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return NotFound();
            }

            var viewModel = new DeptStudentReportViewModel();

            viewModel.DepartmentName = department.Name;

            int studentCount = department.Students.Count;
            if (studentCount > 50)
            {
                viewModel.DepartmentState = "Main";
            }
            else
            {
                viewModel.DepartmentState = "Branch";
            }

            var oldStudents = department.Students
                                .Where(s => s.Age > 25)
                                .ToList();

            foreach (var student in oldStudents)
            {
                viewModel.OldStudentsDropdown.Add(new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Text = student.Name,
                    Value = student.Id.ToString()
                });
            }

            return View(viewModel);
        }
       
    }
}