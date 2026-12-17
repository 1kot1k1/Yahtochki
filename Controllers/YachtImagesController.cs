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
    public class YachtImagesController : Controller
    {
        private readonly AppDbContext _context;

        public YachtImagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int yachtId, string url)
        {
            var yacht = await _context.Yachts.FindAsync(yachtId);
            if (yacht == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var photoUri) ||
                (photoUri.Scheme != Uri.UriSchemeHttp && photoUri.Scheme != Uri.UriSchemeHttps))
            {
                TempData["PhotoError"] = "Укажи корректную ссылку на изображение (http или https).";
                return RedirectToAction("Details", "Yachts", new { id = yachtId });
            }

            _context.YachtImages.Add(new YachtImage { YachtId = yachtId, Url = url.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Yachts", new { id = yachtId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromYacht(int id, int yachtId)
        {
            var image = await _context.YachtImages.FirstOrDefaultAsync(photo => photo.Id == id && photo.YachtId == yachtId);
            if (image == null)
            {
                return NotFound();
            }

            _context.YachtImages.Remove(image);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Yachts", new { id = yachtId });
        }

        // GET: YachtImages
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.YachtImages.Include(y => y.Yacht);
            return View(await appDbContext.ToListAsync());
        }

        // GET: YachtImages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yachtImage = await _context.YachtImages
                .Include(y => y.Yacht)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yachtImage == null)
            {
                return NotFound();
            }

            return View(yachtImage);
        }

        // GET: YachtImages/Create
        public IActionResult Create()
        {
            ViewData["YachtId"] = new SelectList(_context.Yachts, "Id", "Name");
            return View();
        }

        // POST: YachtImages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Url,YachtId")] YachtImage yachtImage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(yachtImage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["YachtId"] = new SelectList(_context.Yachts, "Id", "Name", yachtImage.YachtId);
            return View(yachtImage);
        }

        // GET: YachtImages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yachtImage = await _context.YachtImages.FindAsync(id);
            if (yachtImage == null)
            {
                return NotFound();
            }
            ViewData["YachtId"] = new SelectList(_context.Yachts, "Id", "Name", yachtImage.YachtId);
            return View(yachtImage);
        }

        // POST: YachtImages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Url,YachtId")] YachtImage yachtImage)
        {
            if (id != yachtImage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(yachtImage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!YachtImageExists(yachtImage.Id))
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
            ViewData["YachtId"] = new SelectList(_context.Yachts, "Id", "Id", yachtImage.YachtId);
            return View(yachtImage);
        }

        // GET: YachtImages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var yachtImage = await _context.YachtImages
                .Include(y => y.Yacht)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yachtImage == null)
            {
                return NotFound();
            }

            return View(yachtImage);
        }

        // POST: YachtImages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var yachtImage = await _context.YachtImages.FindAsync(id);
            if (yachtImage != null)
            {
                _context.YachtImages.Remove(yachtImage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool YachtImageExists(int id)
        {
            return _context.YachtImages.Any(e => e.Id == id);
        }
    }
}
