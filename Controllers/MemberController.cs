using GymManagment.Bll.Services.Interface;
using GymManagment.Bll.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Pl.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberSerices _memberService;

        public MemberController(IMemberSerices memberSerices)
        {
            _memberService = memberSerices;
        }

        // GET: /Member/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetMembersAsync(ct);
            return View(members);
        }

        // GET: /Member/CreateMember
        [HttpGet]
        public IActionResult CreateMember()
        {
            return View(new CreateMemberViewModel()); 
        }

        // POST: /Member/CreateMember
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMember(
            CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model); 

            try
            {
                var result = await _memberService.CreateMemberAsync(model, ct);
                if (result )
                    TempData["Success"] = "Member Created Successfully";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", innerMessage);
                return View(model);
            }
        }
    }
}