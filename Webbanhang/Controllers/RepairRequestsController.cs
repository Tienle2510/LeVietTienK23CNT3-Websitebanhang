using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Webbanhang.Models;

namespace Webbanhang.Controllers
{
    public class RepairRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RepairRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RepairRequests
        public async Task<IActionResult> Index()
        {
            return View(await _context.RepairRequests.ToListAsync());
        }

        // GET: RepairRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repairRequest = await _context.RepairRequests
                .FirstOrDefaultAsync(m => m.Id == id);
            if (repairRequest == null)
            {
                return NotFound();
            }

            return View(repairRequest);
        }

        // GET: RepairRequests/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RepairRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CustomerName,Phone,Email,Address,DeviceModel,ProblemDescription,RequestedAt,Status")] RepairRequest repairRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(repairRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(repairRequest);
        }

        // GET: RepairRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repairRequest = await _context.RepairRequests.FindAsync(id);
            if (repairRequest == null)
            {
                return NotFound();
            }
            return View(repairRequest);
        }

        // POST: RepairRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerName,Phone,Email,Address,DeviceModel,ProblemDescription,RequestedAt,Status")] RepairRequest repairRequest)
        {
            if (id != repairRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(repairRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RepairRequestExists(repairRequest.Id))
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
            return View(repairRequest);
        }

        // GET: RepairRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repairRequest = await _context.RepairRequests
                .FirstOrDefaultAsync(m => m.Id == id);
            if (repairRequest == null)
            {
                return NotFound();
            }

            return View(repairRequest);
        }

        // POST: RepairRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var repairRequest = await _context.RepairRequests.FindAsync(id);
            if (repairRequest != null)
            {
                _context.RepairRequests.Remove(repairRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RepairRequestExists(int id)
        {
            return _context.RepairRequests.Any(e => e.Id == id);
        }
    }
}
