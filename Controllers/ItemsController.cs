using Microsoft.AspNetCore.Mvc;
using Library.Models;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.Controllers
{
    public class ItemsController : Controller
    {
        private readonly LibraryDbContext _context;

        public ItemsController(LibraryDbContext context)
        {
            _context = context;
        }
         
        public async Task<ActionResult> Index()
        {
            try
            {
                var item = await _context.items
                    .Include(s => s.SerialNumber)
                    .Include(c => c.Category)
                    .Include(ic => ic.ItemClients)
                    .ThenInclude(c => c.client)
                    .ToListAsync();
                return View(item);
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        //public async Task<IActionResult> Edit(FromHeaderAttribute id)
        //{
        //    return View(id);
        //}

        public IActionResult Create()
        {
            try
            {
                ViewData["Categories"] = new SelectList(_context.categories, "Id", "Name");
                return View();
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,CategoryId")] Item items)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.items.Add(items);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index");
                }
                return View();
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewData["Categories"] = new SelectList(_context.categories, "Id", "Name");
                var it = await _context.items.FirstOrDefaultAsync(x => x.Id == id);
                return View(it);
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,CategoryId")] Item it)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.items.Update(it);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                return View();
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = _context.items.FirstOrDefault(x => x.Id == id);
                return View(item);
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

        [HttpPost,ActionName("Delete") ]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var item = await _context.items.FindAsync(id);
                if (item != null)
                {
                    _context.items.Remove(item);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                throw new Exception($"Index {ex}");
            }
        }

    }
}
