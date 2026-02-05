using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using DocumentManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;

namespace DocumentManagementSystem.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly IDocumentProcessor _documentProcessor;
        private readonly IDuplicateChecker _duplicateChecker;
        private readonly ApplicationDbContext _context;

        public DocumentsController(
            IDocumentProcessor documentProcessor,
            IDuplicateChecker duplicateChecker,
            ApplicationDbContext context)
        {
            _documentProcessor = documentProcessor;
            _duplicateChecker = duplicateChecker;
            _context = context;
        }

        // ================= LIST =================
        public async Task<IActionResult> Index()
        {
            var documents = await _context.Documents
                .OrderByDescending(d => d.UploadDate)
                .ToListAsync();
            return View(documents);
        }

        // ================= UPLOAD =================
        [HttpGet]
        public IActionResult Upload()
        {
            return View(new UploadDocumentModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(UploadDocumentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            byte[] fileContent;
            using (var ms = new MemoryStream())
            {
                await model.File.CopyToAsync(ms);
                fileContent = ms.ToArray();
            }

            string fileHash = ComputeFileHash(fileContent);

            // 🔥 HARD BLOCK: HASH DUPLICATE
            if (await _context.Documents.AnyAsync(d => d.FileHash == fileHash))
            {
                ModelState.AddModelError(string.Empty,
                    "⚠️ This exact file has already been uploaded.");
                return View(model);
            }

            var extracted = await _documentProcessor.ProcessDocument(fileContent);

            var document = new Document
            {
                FileName = model.File.FileName,
                FileType = model.File.ContentType,
                FileSize = model.File.Length,
                FileContent = fileContent,
                FileHash = fileHash,
                UploadDate = DateTime.UtcNow,
                UploadedById = userId,

                VendorName = extracted.VendorName,
                InvoiceNumber = extracted.InvoiceNumber,
                InvoiceDate = extracted.InvoiceDate,
                TotalAmount = extracted.TotalAmount,
                VATAmount = extracted.VATAmount,

                Status = DocumentStatus.Pending,
                CurrentStep = 1,
                ExtractedDataJson = JsonSerializer.Serialize(extracted)
            };

            // 🔍 BUSINESS DUPLICATE CHECK
            var duplicateCheck = await _duplicateChecker.CheckForDuplicates(document);
            if (duplicateCheck.IsDuplicate)
            {
                ModelState.AddModelError(string.Empty,
                    $"⚠️ Duplicate detected based on {duplicateCheck.DetectionMethod}. Upload blocked.");
                return View(model);
            }

            document.IsDuplicate = false;
            document.DuplicateDetectionMethod = "None";

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Document uploaded successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ================= DETAILS =================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var doc = await _context.Documents.FirstOrDefaultAsync(d => d.Id == id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        // ================= EDIT =================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            var model = new UploadDocumentModel
            {
                // File cannot be edited, only metadata
                DocumentType = DocumentType.Invoice // Default
            };
            return View(doc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Document model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            // 🔹 Re-check duplicates based on business data
            var duplicateCheck = await _duplicateChecker.CheckForDuplicates(model);
            model.IsDuplicate = duplicateCheck.IsDuplicate;
            model.DuplicateDetectionMethod = duplicateCheck.DetectionMethod;

            _context.Documents.Update(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Document updated successfully!";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        // ================= DELETE =================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doc = await _context.Documents
                .Include(d => d.ApprovalHistories)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null) return NotFound();

            if (doc.ApprovalHistories.Any())
                _context.ApprovalHistories.RemoveRange(doc.ApprovalHistories);

            _context.Documents.Remove(doc);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Document deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ================= HASH =================
        private static string ComputeFileHash(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }

    // ================= VIEW MODEL =================
    public class UploadDocumentModel
    {
        [Required(ErrorMessage = "Please select a file")]
        public IFormFile File { get; set; }

        [Required]
        public DocumentType DocumentType { get; set; }
    }

    public enum DocumentType
    {
        Invoice,
        CreditNote,
        Receipt,
        Contract
    }
}
