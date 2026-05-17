
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Models;
using GLMS.Data;

public class ServiceRequests1Controller : Controller
{
    private readonly AppDbContext _context;

    public ServiceRequests1Controller(AppDbContext context)
    {
        _context = context;
    }

    // GET: SERVICEREQUESTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ServiceRequests.ToListAsync());
    }

    // GET: SERVICEREQUESTS/Details/5
    public async Task<IActionResult> Details(int? servicerequestid)
    {
        if (servicerequestid == null)
        {
            return NotFound();
        }

        var servicerequest = await _context.ServiceRequests
            .FirstOrDefaultAsync(m => m.ServiceRequestId == servicerequestid);
        if (servicerequest == null)
        {
            return NotFound();
        }

        return View(servicerequest);
    }

    // GET: SERVICEREQUESTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SERVICEREQUESTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ServiceRequestId,ContractId,Contract,Description,CostUSD,ExchangeRate,CostZAR,Status")] ServiceRequest servicerequest)
    {
        if (ModelState.IsValid)
        {
            _context.Add(servicerequest);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(servicerequest);
    }

    // GET: SERVICEREQUESTS/Edit/5
    public async Task<IActionResult> Edit(int? servicerequestid)
    {
        if (servicerequestid == null)
        {
            return NotFound();
        }

        var servicerequest = await _context.ServiceRequests.FindAsync(servicerequestid);
        if (servicerequest == null)
        {
            return NotFound();
        }
        return View(servicerequest);
    }

    // POST: SERVICEREQUESTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? servicerequestid, [Bind("ServiceRequestId,ContractId,Contract,Description,CostUSD,ExchangeRate,CostZAR,Status")] ServiceRequest servicerequest)
    {
        if (servicerequestid != servicerequest.ServiceRequestId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(servicerequest);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceRequestExists(servicerequest.ServiceRequestId))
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
        return View(servicerequest);
    }

    // GET: SERVICEREQUESTS/Delete/5
    public async Task<IActionResult> Delete(int? servicerequestid)
    {
        if (servicerequestid == null)
        {
            return NotFound();
        }

        var servicerequest = await _context.ServiceRequests
            .FirstOrDefaultAsync(m => m.ServiceRequestId == servicerequestid);
        if (servicerequest == null)
        {
            return NotFound();
        }

        return View(servicerequest);
    }

    // POST: SERVICEREQUESTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? servicerequestid)
    {
        var servicerequest = await _context.ServiceRequests.FindAsync(servicerequestid);
        if (servicerequest != null)
        {
            _context.ServiceRequests.Remove(servicerequest);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ServiceRequestExists(int? servicerequestid)
    {
        return _context.ServiceRequests.Any(e => e.ServiceRequestId == servicerequestid);
    }
}
