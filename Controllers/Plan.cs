using GymSystem.DbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanRepository _planRepository;

        public PlanController(IplanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan is null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}