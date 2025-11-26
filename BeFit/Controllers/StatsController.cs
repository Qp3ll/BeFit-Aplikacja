using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;   

        public StatsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var fourWeeksAgo = DateTime.Now.AddDays(-28);
            var userId = _userManager.GetUserId(User);

            var query = _context.ExercisesInSessions
                .Where(e => e.UserId == userId)                  
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSess)
                .Where(e => e.TrainingSess != null &&
                            e.TrainingSess.StartTime >= DateTime.Now.AddDays(-28));

            var stats = await query
                .GroupBy(e => e.ExerciseType!.Name)
                .Select(g => new ExerciseStats
                {
                    NazwaCwiczenia = g.Key,
                    IloscPowtorzen = g.Count(),
                    WszystkiePowtorzenia = g.Sum(x => x.Serie * x.PowtorzeniaNaSerie),
                    SredniCiezar = g.Average(x => x.Obciazenie),
                    MaxCiezar = g.Max(x => x.Obciazenie)
                })
                .OrderBy(x => x.NazwaCwiczenia)
                .ToListAsync();

            return View(stats);
        }
    }
}
