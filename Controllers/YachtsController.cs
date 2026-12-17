using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AzureYachts.Data;
using AzureYachts.Models;

namespace AzureYachts.Controllers
{
    public class YachtsController : Controller
    {
        private readonly AppDbContext _context;

        public YachtsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Yachts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Yachts.ToListAsync());
        }

        // GET: Yachts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yacht = await _context.Yachts
                .Include(m => m.Images)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yacht == null)
            {
                return NotFound();
            }

            return View(yacht);
        }

        // GET: Yachts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Yachts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,ImageUrl,Description,Length,Cabins,Speed")] Yacht yacht)
        {
            if (ModelState.IsValid)
            {
                _context.Add(yacht);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(yacht);
        }

        // GET: Yachts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yacht = await _context.Yachts.FindAsync(id);
            if (yacht == null)
            {
                return NotFound();
            }
            return View(yacht);
        }

        // POST: Yachts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,ImageUrl,Description,Length,Cabins,Speed")] Yacht yacht)
        {
            if (id != yacht.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(yacht);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!YachtExists(yacht.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(yacht);
        }

        // GET: Yachts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yacht = await _context.Yachts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yacht == null)
            {
                return NotFound();
            }

            return View(yacht);
        }

        // POST: Yachts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var yacht = await _context.Yachts.FindAsync(id);
            if (yacht != null)
            {
                _context.Yachts.Remove(yacht);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool YachtExists(int id)
        {
            return _context.Yachts.Any(e => e.Id == id);
        }
    }
}
