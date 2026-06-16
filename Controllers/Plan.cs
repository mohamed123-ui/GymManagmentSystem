using GymManagment.Dal.Repository.Interface;
using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IGenericRepository<Plan> _planRepository;

        public PlanController(IGenericRepository<Plan> planRepository)
        {
            _planRepository = planRepository;
        }

        // GET: /Plan
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }

        // GET: /Plan/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan is null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }

        // GET: /Plan/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Plan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Plan plan)
        {
            if (!ModelState.IsValid)
                return View(plan);

            await _planRepository.AddAsync(plan);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Plan/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan is null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }

        // POST: /Plan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Plan plan)
        {
            if (!ModelState.IsValid)
                return View(plan);

            await _planRepository.UpdateAsync(plan);

            return RedirectToAction(nameof(Index));
        }

        // POST: /Plan/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan is null)
                return RedirectToAction(nameof(Index));

            await _planRepository.DeleteAsync(plan);

            return RedirectToAction(nameof(Index));
        }
    }
}