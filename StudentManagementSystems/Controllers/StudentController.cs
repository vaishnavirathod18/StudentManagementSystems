using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystems.Data;
using StudentManagementSystems.Models;

namespace StudentManagementSystems.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Students
        //public async Task<IActionResult> Index()
        //{
        //    var students = await _context.Students.ToListAsync();
        //    return View(students);
        //}

        //public async Task<IActionResult> Index(string searchString)
        //{
        //    var students = _context.Students.AsQueryable();

        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        students = students.Where(s =>
        //            s.Name.Contains(searchString) ||
        //            s.City.Contains(searchString));
        //    }

        //   // ViewBag.SearchString = searchString;

        //    ViewBag.SearchString = searchString;

        //    // Dashboard Data
        //    ViewBag.TotalStudents = await _context.Students.CountAsync();
        //    ViewBag.TotalCities = await _context.Students
        //        .Select(s => s.City)
        //        .Distinct()
        //        .CountAsync();

        //    return View(await students.ToListAsync());

        //   // return View(await students.ToListAsync());
        //}

        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            var students = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s =>
                    s.Name.Contains(searchString) ||
                    s.City.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;

                default:
                    students = students.OrderBy(s => s.Name);
                    break;
            }

            ViewBag.SearchString = searchString;
            ViewBag.NameSortParm = sortOrder == "name_desc" ? "" : "name_desc";

            ViewBag.TotalStudents = await _context.Students.CountAsync();

            ViewBag.TotalCities = await _context.Students
                .Select(s => s.City)
                .Distinct()
                .CountAsync();

            return View(await students.ToListAsync());
        }

        // Create Student
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Students student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // Edit Student
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Students student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // Delete Student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}