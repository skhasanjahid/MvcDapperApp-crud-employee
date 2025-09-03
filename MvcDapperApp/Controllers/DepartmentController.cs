using Microsoft.AspNetCore.Mvc;
using MvcDapperApp.Models;
using MvcDapperApp.Repository;

namespace MvcDapperApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DepartmentRepository _repo;
        public DepartmentController(DepartmentRepository repo) => _repo = repo;

        public async Task<IActionResult> Index()
        {
            var list = await _repo.GetAll();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.Add(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repo.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.Update(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
