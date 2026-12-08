using Microsoft.AspNetCore.Mvc;
using LetsGoLetsGetJacked.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LetsGoLetsGetJacked.Services;
namespace LetsGoLetsGetJacked.Controllers
{
    [Authorize]
    public class WorkoutSessionsController : Controller
    {
        private readonly WorkoutSessionService workoutSessionService;
        public WorkoutSessionsController(WorkoutSessionService workoutSessionService)
        {
            this.workoutSessionService = workoutSessionService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Challenge();
            }
            var workouts = await workoutSessionService.GetUserWorkoutSessionsAsync(userId);
            return View(workouts);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutSession workoutSession)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Challenge();
                }
                await workoutSessionService.CreateAsync(workoutSession, userId);
                return RedirectToAction(nameof(Index));
            }
            return View(workoutSession);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Challenge();
            }
            var workout = await workoutSessionService.GetWorkoutAsync(id.Value, userId);
            if (workout == null)
            {
                return NotFound();
            }
            return View(workout);
        }
        [Authorize]
        public async Task<IActionResult> AddSet(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Challenge();
            }
            var workout = await workoutSessionService.GetWorkoutAsync(id, userId);
            if (workout == null)
            {
                return NotFound();
            }
            var exercises = await workoutSessionService.GetAvailableExercisesAsync(userId);
            ViewData["Exercises"] = new SelectList(exercises, "Id", "Name");
            var workoutSet = new WorkoutSet
            {
                WorkoutSessionId = workout.Id,
                SetNumber = workout.Sets.Count + 1
            };
            ViewData["WorkoutName"] = workout.Name;
            return View(workoutSet);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSet(WorkoutSet workoutSet)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Challenge();
            }
            var workout = await workoutSessionService.GetWorkoutAsync(workoutSet.WorkoutSessionId, userId);
            if (workout == null)
            {
                return NotFound();
            }
            if(!await workoutSessionService.IsExerciseAvailableAsync(workoutSet.ExerciseId, userId))
            {
                ModelState.AddModelError(nameof(workoutSet.ExerciseId), "Please enter a valid exercise.");
            }
            if (ModelState.IsValid)
            {
                var added = await workoutSessionService.AddSetAsync(workoutSet, userId);
                if (!added) return NotFound();
                return RedirectToAction(nameof(Details), new { id = workoutSet.WorkoutSessionId });
            }
            var exercises = await workoutSessionService.GetAvailableExercisesAsync(userId);
            ViewData["Exercises"] = new SelectList(exercises, "Id", "Name", workoutSet.ExerciseId); ;
            ViewData["WorkoutName"] = workout.Name;
            return View(workoutSet);
        }
    }
}
