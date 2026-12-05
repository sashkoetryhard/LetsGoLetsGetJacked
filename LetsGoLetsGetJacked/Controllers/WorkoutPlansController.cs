using AutoMapper;
using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Services;
using LetsGoLetsGetJacked.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace LetsGoLetsGetJacked.Controllers
{
    [Authorize]
    public class WorkoutPlansController : Controller
    {
        private readonly WorkoutPlanService workoutPlanService;
        private readonly IMapper mapper;
        public WorkoutPlansController(WorkoutPlanService workoutPlanService, IMapper mapper)
        {
            this.workoutPlanService = workoutPlanService;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var plans = await workoutPlanService.GetUserPlansAsync(userId);
            var viewModel = mapper.Map<List<WorkoutPlanViewModel>>(plans);
            return View(viewModel);
        }
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var plan = await workoutPlanService.GetPlanAsync(id, userId);
            if (plan == null) return NotFound();
            var viewModel = mapper.Map<WorkoutPlanViewModel>(plan);
            return View(viewModel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutPlanViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var workoutPlan = mapper.Map<WorkoutPlan>(model);
            workoutPlan.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await workoutPlanService.CreatePlanAsync(workoutPlan);
            return RedirectToAction(nameof(Index));
        }
    }
}
