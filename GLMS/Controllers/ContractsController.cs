using GLMS.Data;
using GLMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly AppDbContext _context;

        public ContractsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var contracts = await _context.Contracts.Include(c => c.Client).ToListAsync();
            return View(contracts);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract, IFormFile signedAgreement)
        {
            if (ModelState.IsValid)
            {
                if (signedAgreement != null)
                {
                    if (signedAgreement.ContentType != "application/pdf")
                    {
                        ModelState.AddModelError("SignedAgreement", "Only PDF files are allowed.");
                        return View(contract);
                    }

                    var filePath = Path.Combine("wwwroot/files", signedAgreement.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await signedAgreement.CopyToAsync(stream);
                    }
                    contract.SignedAgreementPath = "/files/" + signedAgreement.FileName;
                }

                _context.Add(contract);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(contract);
        }
    }
}
