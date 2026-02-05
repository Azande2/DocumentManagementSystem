using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Manager,Reviewer")]
    public class ApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Approval
        public async Task<IActionResult> Index(string status = "Pending")
        {
            IQueryable<Document> query = _context.Documents;

            // Filter by status without using ToString()
            if (status == "Pending")
            {
                query = query.Where(d => d.Status == DocumentStatus.Pending);
            }
            else if (status == "Approved")
            {
                query = query.Where(d => d.Status == DocumentStatus.Approved);
            }
            else if (status == "Rejected")
            {
                query = query.Where(d => d.Status == DocumentStatus.Rejected);
            }
            // If status is "All" or anything else, don't filter (show all)

            var documents = await query
                .OrderByDescending(d => d.UploadDate)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            return View(documents);
        }

        // GET: Approval/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var document = await _context.Documents
                .FirstOrDefaultAsync(m => m.Id == id);

            if (document == null)
            {
                return NotFound();
            }

            return View(document);
        }

        // POST: Approval/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return NotFound();
            }

            document.Status = DocumentStatus.Approved;
            _context.Update(document);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Document '{document.InvoiceNumber}' has been approved.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Approval/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return NotFound();
            }

            document.Status = DocumentStatus.Rejected;
            _context.Update(document);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Document '{document.InvoiceNumber}' has been rejected.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Approval/Reset/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset(int id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return NotFound();
            }

            document.Status = DocumentStatus.Pending;
            _context.Update(document);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Document '{document.InvoiceNumber}' status has been reset to Pending.";
            return RedirectToAction(nameof(Index));
        }
    }
}