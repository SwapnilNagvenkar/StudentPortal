using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Web.Data;
using StudentPortal.Web.Models;
using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDBContext dBContext;
        public StudentsController(ApplicationDBContext dBContext) 
        {
            this.dBContext = dBContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                // If the user left a field empty, return to the "Add" page with the error messages visible.
                return View(viewModel);
            }

            var student = new Student()
            {
                Name = viewModel.Name,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                Subscribed = viewModel.Subscribed
            };
            await dBContext.Students.AddAsync(student);
            await dBContext.SaveChangesAsync(); // when this line is executed, changes will be saved to DB

            return View();
        }

        //[HttpGet]
        //public async Task<IActionResult> List() //used to retrieve list from DB
        //{
        //    var student = await dBContext.Students.ToListAsync();

        //    return View(student);
        //}

        [HttpGet]
        public async Task<IActionResult> List(string searchString)
        {
            //Get all students from the database as a queryable list
            var studentsQuery = dBContext.Students.AsQueryable();

            //If the user typed something, filter the query
            if (!string.IsNullOrEmpty(searchString))
            {
                // This filters the database results by name (case-insensitive)
                studentsQuery = studentsQuery.Where(s => s.Name.Contains(searchString));
            }

            //Convert the query to a list and send it to the View
            var students = await studentsQuery.ToListAsync();

            //We pass the search string back to the view so the search box keeps the text
            ViewData["CurrentFilter"] = searchString;

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id) //used to retrieve list from DB
        {
            var student = await dBContext.Students.FindAsync(id);

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student viewModel)
        {
            if (!ModelState.IsValid)
            {
                // If the user left a field empty, return to the "Add" page with the error messages visible.
                return View(viewModel);
            }

            var student = await dBContext.Students.FindAsync(viewModel.Id);

            if(student is not null)
            {
                student.Name = viewModel.Name;
                student.Email = viewModel.Email;
                student.Phone = viewModel.Phone;
                student.Subscribed = viewModel.Subscribed;

                await dBContext.SaveChangesAsync();
            }
            
            return RedirectToAction("List", "Students"); //if update is successfull, we returning back to list of student
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Student viewModel)
        {
            var student = await dBContext.Students.
                AsNoTracking().FirstOrDefaultAsync(x => x.Id == viewModel.Id);

            if (student is not null)
            {
                dBContext.Students.Remove(viewModel);
                await dBContext.SaveChangesAsync();
            }

            return RedirectToAction("List", "Students"); //if update is successfull, we returning back to list of student
        }
    }
}
