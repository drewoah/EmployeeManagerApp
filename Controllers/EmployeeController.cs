using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagerApp.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: READ ALL
        public IActionResult Index()
        {
            IEnumerable<Employee> objEmployeeList = _db.Employees.ToList();
            return View(objEmployeeList);
        }

        // GET: Show Form
        public IActionResult Create()
        {
            return View();
        }

        // POST: Save to Database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee obj)
        {
            if (ModelState.IsValid)
            {
                _db.Employees.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // GET: Details
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var obj = _db.Employees.Find(id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        // GET: Edit form
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var obj = _db.Employees.Find(id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        // POST: Save edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee obj)
        {
            if (ModelState.IsValid)
            {
                _db.Employees.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // GET: Delete confirmation
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var obj = _db.Employees.Find(id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        // POST: Confirm delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int? id)
        {
            var obj = _db.Employees.Find(id);
            if (obj == null) return NotFound();
            _db.Employees.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}