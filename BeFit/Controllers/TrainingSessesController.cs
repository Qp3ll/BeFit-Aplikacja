using System;
using System.Collections.Generic;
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
    public class TrainingSessesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;   

        public TrainingSessesController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TrainingSesses
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var list = await _context.TrainingSessions
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return View(list);
            
        }
        


        // GET: TrainingSesses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSess = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trainingSess == null)
            {
                return NotFound();
            }

            return View(trainingSess);
        }

        // GET: TrainingSesses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TrainingSesses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StartTime,EndTime")] TrainingSess trainingSess)
        {

            var userId = _userManager.GetUserId(User);
            var userName = User.Identity?.Name ?? string.Empty;

            trainingSess.UserId = userId;
            trainingSess.NazwaUzytkownika = userName;

            if (ModelState.IsValid)
            {
                _context.Add(trainingSess);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(trainingSess);
        }


        // GET: TrainingSesses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var trainingSess = await _context.TrainingSessions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (trainingSess == null) return NotFound(); // albo Forbid()

            return View(trainingSess);
        }

        // POST: TrainingSesses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainingSess trainingSess)
        {
            if (id != trainingSess.Id) return NotFound();

            var userId = _userManager.GetUserId(User);

            if (ModelState.IsValid)
            {
                try
                {
                    // upewniamy się, że nadal przypisane do aktualnego usera
                    trainingSess.UserId = userId;

                    _context.Update(trainingSess);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TrainingSessions.Any(e => e.Id == trainingSess.Id && e.UserId == userId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(trainingSess);
        }

        // GET: TrainingSesses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSess = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trainingSess == null)
            {
                return NotFound();
            }

            return View(trainingSess);
        }

        // POST: TrainingSesses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainingSess = await _context.TrainingSessions.FindAsync(id);
            if (trainingSess != null)
            {
                _context.TrainingSessions.Remove(trainingSess);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingSessExists(int id)
        {
            return _context.TrainingSessions.Any(e => e.Id == id);
        }
    }
}
