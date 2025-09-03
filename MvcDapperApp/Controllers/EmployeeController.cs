using Microsoft.AspNetCore.Mvc;
using MvcDapperApp.Models;
using MvcDapperApp.Repository;

namespace MvcDapperApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _empRepo;
        private readonly DepartmentRepository _deptRepo;

        public EmployeeController(EmployeeRepository empRepo, DepartmentRepository deptRepo)
        {
            _empRepo = empRepo;
            _deptRepo = deptRepo;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _empRepo.GetAll();
            return View(employees);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _deptRepo.GetAll();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _empRepo.Add(emp);
                return RedirectToAction("Index");
            }
            ViewBag.Departments = await _deptRepo.GetAll();
            return View(emp);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _empRepo.GetById(id);
            if (emp == null) return NotFound();

            ViewBag.Departments = await _deptRepo.GetAll();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _empRepo.Update(emp);
                return RedirectToAction("Index");
            }
            ViewBag.Departments = await _deptRepo.GetAll();
            return View(emp);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _empRepo.Delete(id);
            return RedirectToAction("Index");
        }


        // ✅ New Details Action
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var emp = await _empRepo.GetById(id);
            if (emp == null) return NotFound();

            return View(emp);
        }
    }
}
