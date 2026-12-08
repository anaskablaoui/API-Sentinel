
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APiSentinel.Models;
using APiSentinel.Data;

public class AppEnvironmentsController : Controller
{
    private readonly ApiMonitoringContext _context;

    public AppEnvironmentsController(ApiMonitoringContext context)
    {
        _context = context;
    }

    // GET: APPENVIRONMENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Environments.ToListAsync());
    }

    // GET: APPENVIRONMENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appenvironment = await _context.Environments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (appenvironment == null)
        {
            return NotFound();
        }

        return View(appenvironment);
    }

    // GET: APPENVIRONMENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: APPENVIRONMENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ProjectId,Name,Variables,ApiRequests,Project")] AppEnvironment appenvironment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(appenvironment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(appenvironment);
    }

    // GET: APPENVIRONMENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appenvironment = await _context.Environments.FindAsync(id);
        if (appenvironment == null)
        {
            return NotFound();
        }
        return View(appenvironment);
    }

    // POST: APPENVIRONMENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ProjectId,Name,Variables,ApiRequests,Project")] AppEnvironment appenvironment)
    {
        if (id != appenvironment.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(appenvironment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppEnvironmentExists(appenvironment.Id))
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
        return View(appenvironment);
    }

    // GET: APPENVIRONMENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appenvironment = await _context.Environments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (appenvironment == null)
        {
            return NotFound();
        }

        return View(appenvironment);
    }

    // POST: APPENVIRONMENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var appenvironment = await _context.Environments.FindAsync(id);
        if (appenvironment != null)
        {
            _context.Environments.Remove(appenvironment);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AppEnvironmentExists(int? id)
    {
        return _context.Environments.Any(e => e.Id == id);
    }
}
