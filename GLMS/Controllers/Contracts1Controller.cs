
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Models;
using GLMS.Data;

public class Contracts1Controller : Controller
{
    private readonly AppDbContext _context;

    public Contracts1Controller(AppDbContext context)
    {
        _context = context;
    }

    // GET: CONTRACTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Contracts.ToListAsync());
    }

    // GET: CONTRACTS/Details/5
    public async Task<IActionResult> Details(int? contractid)
    {
        if (contractid == null)
        {
            return NotFound();
        }

        var contract = await _context.Contracts
            .FirstOrDefaultAsync(m => m.ContractId == contractid);
        if (contract == null)
        {
            return NotFound();
        }

        return View(contract);
    }

    // GET: CONTRACTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONTRACTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ContractId,ClientId,Client,StartDate,EndDate,Status,ServiceLevel,SignedAgreementPath,ServiceRequests")] Contract contract)
    {
        if (ModelState.IsValid)
        {
            _context.Add(contract);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(contract);
    }

    // GET: CONTRACTS/Edit/5
    public async Task<IActionResult> Edit(int? contractid)
    {
        if (contractid == null)
        {
            return NotFound();
        }

        var contract = await _context.Contracts.FindAsync(contractid);
        if (contract == null)
        {
            return NotFound();
        }
        return View(contract);
    }

    // POST: CONTRACTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? contractid, [Bind("ContractId,ClientId,Client,StartDate,EndDate,Status,ServiceLevel,SignedAgreementPath,ServiceRequests")] Contract contract)
    {
        if (contractid != contract.ContractId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(contract);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContractExists(contract.ContractId))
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
        return View(contract);
    }

    // GET: CONTRACTS/Delete/5
    public async Task<IActionResult> Delete(int? contractid)
    {
        if (contractid == null)
        {
            return NotFound();
        }

        var contract = await _context.Contracts
            .FirstOrDefaultAsync(m => m.ContractId == contractid);
        if (contract == null)
        {
            return NotFound();
        }

        return View(contract);
    }

    // POST: CONTRACTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? contractid)
    {
        var contract = await _context.Contracts.FindAsync(contractid);
        if (contract != null)
        {
            _context.Contracts.Remove(contract);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ContractExists(int? contractid)
    {
        return _context.Contracts.Any(e => e.ContractId == contractid);
    }
}
