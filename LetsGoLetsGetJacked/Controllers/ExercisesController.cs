using Microsoft.AspNetCore.Mvc;
using LetsGoLetsGetJacked.Data;
using Microsoft.EntityFrameworkCore;
using LetsGoLetsGetJacked.Models;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace LetsGoLetsGetJacked.Controllers
{
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString, int pageNumber = 1)
        {
            int pageSize = 6;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercises = _context.Exercises
                .Where(ui => ui.UserId == null || ui.UserId == userId);
            if(!string.IsNullOrEmpty(searchString))
            {
                exercises = exercises.Where(n => n.Name.Contains(searchString) || n.MuscleGroup.Contains(searchString));
            }
            int totalExercises = await exercises.CountAsync();
            var exercisesList = await exercises
                .OrderBy(n => n.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = Math.Ceiling(totalExercises / (double)pageSize);
            ViewData["CurrentFilter"] = searchString;
            return View(exercisesList);
        }
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exercise exercise)
        {
            if(ModelState.IsValid)
            {
                if(User.IsInRole("Administrator"))
                {
                    exercise.UserId = null;
                }
                else
                {
                    exercise.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exercise);
        }
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.Exercises.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
            if (exercise == null)
            {
                return NotFound();
            }
            return View(exercise);
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exercise exercise)
        {
            if (id != exercise.Id)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingExercise = await _context.Exercises.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
            if(existingExercise == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                existingExercise.Name = exercise.Name;
                existingExercise.MuscleGroup = exercise.MuscleGroup;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exercise);
        }
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.Exercises.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
            if (exercise == null)
            {
                return NotFound();
            }
            return View(exercise);
        }
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.Exercises.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
            if (exercise == null)
            {
                return NotFound();
            }
            var planExercises = await _context.WorkoutPlanExercises
                .Where(wpe => wpe.ExerciseId == id)
                .ToListAsync();
            _context.WorkoutPlanExercises.RemoveRange(planExercises);
            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
