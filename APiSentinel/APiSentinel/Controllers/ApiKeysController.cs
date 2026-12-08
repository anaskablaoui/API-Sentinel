
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APiSentinel.Models;
using APiSentinel.Data;

public class ApiKeysController : Controller
{
    private readonly ApiMonitoringContext _context;

    public ApiKeysController(ApiMonitoringContext context)
    {
        _context = context;
    }

    // GET: APIKEYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ApiKeys.ToListAsync());
    }

    // GET: APIKEYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var apikey = await _context.ApiKeys
            .FirstOrDefaultAsync(m => m.Id == id);
        if (apikey == null)
        {
            return NotFound();
        }

        return View(apikey);
    }

    // GET: APIKEYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: APIKEYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,OrganizationId,Name,KeyHash,Scopes,ExpiresAt,LastUsedAt,Organization")] ApiKey apikey)
    {
        if (ModelState.IsValid)
        {
            _context.Add(apikey);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(apikey);
    }

    // GET: APIKEYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var apikey = await _context.ApiKeys.FindAsync(id);
        if (apikey == null)
        {
            return NotFound();
        }
        return View(apikey);
    }

    // POST: APIKEYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,OrganizationId,Name,KeyHash,Scopes,ExpiresAt,LastUsedAt,Organization")] ApiKey apikey)
    {
        if (id != apikey.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(apikey);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApiKeyExists(apikey.Id))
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
        return View(apikey);
    }

    // GET: APIKEYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var apikey = await _context.ApiKeys
            .FirstOrDefaultAsync(m => m.Id == id);
        if (apikey == null)
        {
            return NotFound();
        }

        return View(apikey);
    }

    // POST: APIKEYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var apikey = await _context.ApiKeys.FindAsync(id);
        if (apikey != null)
        {
            _context.ApiKeys.Remove(apikey);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ApiKeyExists(int? id)
    {
        return _context.ApiKeys.Any(e => e.Id == id);
    }
}
