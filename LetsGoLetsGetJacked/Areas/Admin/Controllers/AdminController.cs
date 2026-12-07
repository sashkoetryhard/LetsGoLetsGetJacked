using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LetsGoLetsGetJacked.Data;
namespace LetsGoLetsGetJacked.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext context;
        public AdminController(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await context.Users.CountAsync();
            ViewBag.TotalExercises = await context.Exercises.CountAsync();
            ViewBag.TotalWorkoutPlans = await context.WorkoutPlans.CountAsync();
            ViewBag.TotalWorkoutSessions = await context.WorkoutSessions.CountAsync();
            return View();
        }
        public async Task<IActionResult> Exercises()
        {
            var exercises = await context.Exercises.Where(ui => ui.UserId == null).ToListAsync();
            return View(exercises);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExercise(int id)
        {
            var exercise = await context.Exercises.FirstOrDefaultAsync(ui => ui.Id == id && ui.UserId == null);
            if(exercise == null)
            {
                return NotFound();
            }
            var planExercises = await context.WorkoutPlanExercises
                .Where(wpe => wpe.ExerciseId == id)
                .ToListAsync();
            context.WorkoutPlanExercises.RemoveRange(planExercises);
            context.Exercises.Remove(exercise);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Exercises));
        }
    }
}
