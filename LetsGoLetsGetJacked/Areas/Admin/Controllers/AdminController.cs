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
    }
}
