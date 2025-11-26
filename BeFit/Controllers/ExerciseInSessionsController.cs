using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace BeFit.Controllers
{
    [Authorize]
    public class ExerciseInSessionsController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;   

        public ExerciseInSessionsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // GET: ExerciseInSessions
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var data = await _context.ExercisesInSessions
                .Where(e => e.UserId == userId)
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSess)
                .ToListAsync();

            return View(data);
        }


        // GET: ExerciseInSessions/Create
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessId"] = new SelectList(_context.TrainingSessions,"Id","Id");

            return View();
        }


        // POST: ExerciseInSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExerciseInSession exerciseInSession)
        {
            var userId = _userManager.GetUserId(User);
            if (ModelState.IsValid)
            {
                exerciseInSession.UserId = userId;
                _context.ExercisesInSessions.Add(exerciseInSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }


            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseInSession.ExerciseTypeId);
            ViewData["TrainingSessId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "Id", exerciseInSession.TrainingSessId);
            return View(exerciseInSession);
        }



        // GET: ExerciseInSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var exerciseInSession = await _context.ExercisesInSessions.FindAsync(id);
            if (exerciseInSession == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes,"Id","Name",exerciseInSession.ExerciseTypeId);
            ViewData["TrainingSessId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId),"Id","Id",exerciseInSession.TrainingSessId);
            return View(exerciseInSession);
        }

        // POST: ExerciseInSessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExerciseInSession exerciseInSession)
        {
            if (id != exerciseInSession.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exerciseInSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ExercisesInSessions.Any(e => e.Id == exerciseInSession.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            var userId = _userManager.GetUserId(User);

            ViewData["ExerciseTypeId"] = new SelectList( _context.ExerciseTypes,"Id", "Name",exerciseInSession.ExerciseTypeId);
            ViewData["TrainingSessId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId),"Id", "Id",exerciseInSession.TrainingSessId);

            return View(exerciseInSession);
        }

        // GET: ExerciseInSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var exerciseInSession = await _context.ExercisesInSessions
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSess)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (exerciseInSession == null) return NotFound();

            return View(exerciseInSession);
        }

        // POST: ExerciseInSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exerciseInSession = await _context.ExercisesInSessions.FindAsync(id);
            if (exerciseInSession != null)
            {
                _context.ExercisesInSessions.Remove(exerciseInSession);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

