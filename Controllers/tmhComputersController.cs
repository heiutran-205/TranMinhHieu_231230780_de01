using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TranMinhHieu_231230780_de01.Models;

namespace TranMinhHieu_231230780_de01.Controllers
{
    public class tmhComputersController : Controller
    {
        private readonly tmhContext _context;

        public tmhComputersController(tmhContext context)
        {
            _context = context;
        }

        // GET: tmhComputers
        public async Task<IActionResult> Index()
        {
            return View(await _context.tmhComputer.ToListAsync());
        }

        // GET: tmhComputers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tmhComputer = await _context.tmhComputer
                .FirstOrDefaultAsync(m => m.tmhID == id);
            if (tmhComputer == null)
            {
                return NotFound();
            }

            return View(tmhComputer);
        }

        // GET: tmhComputers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: tmhComputers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("tmhID,tmhComName,tmhComPrice,tmhComImage,tmhComStatus")] tmhComputer tmhComputer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tmhComputer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tmhComputer);
        }

        // GET: tmhComputers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tmhComputer = await _context.tmhComputer.FindAsync(id);
            if (tmhComputer == null)
            {
                return NotFound();
            }
            return View(tmhComputer);
        }

        // POST: tmhComputers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("tmhID,tmhComName,tmhComPrice,tmhComImage,tmhComStatus")] tmhComputer tmhComputer)
        {
            if (id != tmhComputer.tmhID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tmhComputer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!tmhComputerExists(tmhComputer.tmhID))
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
            return View(tmhComputer);
        }

        // GET: tmhComputers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tmhComputer = await _context.tmhComputer
                .FirstOrDefaultAsync(m => m.tmhID == id);
            if (tmhComputer == null)
            {
                return NotFound();
            }

            return View(tmhComputer);
        }

        // POST: tmhComputers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tmhComputer = await _context.tmhComputer.FindAsync(id);
            if (tmhComputer != null)
            {
                _context.tmhComputer.Remove(tmhComputer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool tmhComputerExists(int id)
        {
            return _context.tmhComputer.Any(e => e.tmhID == id);
        }
    }
}
