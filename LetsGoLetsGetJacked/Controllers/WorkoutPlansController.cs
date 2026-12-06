using AutoMapper;
using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.Services;
using LetsGoLetsGetJacked.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
            var exercises = await workoutPlanService.GetPlanExercisesAsync(id, userId);
            viewModel.Exercises = mapper.Map<List<WorkoutPlanExerciseViewModel>>(exercises);
            ViewBag.AvailableExercises = new SelectList(await workoutPlanService.GetAvailableExercisesAsync(userId), "Id", "Name");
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExercise(int id, WorkoutPlanViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await workoutPlanService.AddExerciseToPlanAsync(id, model.SelectedExerciseId, userId);
            if (!result) return NotFound();
            return RedirectToAction(nameof(Details), new { id });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveExercise(int id, int exerciseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await workoutPlanService.RemoveExerciseFromPlanAsync(id, exerciseId, userId);
            if (!result) return NotFound();
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
