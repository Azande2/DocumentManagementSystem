using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using DocumentManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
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

        // ================= LIST DOCUMENTS =================
        public async Task<IActionResult> Index()
        {
            var documents = await _context.Documents
                .Include(d => d.UploadedBy)
                .Include(d => d.ApprovalHistories)
                .OrderByDescending(d => d.UploadDate)
                .ToListAsync();

            return View(documents);
        }

        // ================= UPLOAD DOCUMENT =================
        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(UploadDocumentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Load file content
            byte[] fileContent;
            using (var ms = new MemoryStream())
            {
                await model.File.CopyToAsync(ms);
                fileContent = ms.ToArray();
            }

            // 🔹 AI Extraction
            var extractedData = await _documentProcessor.ProcessDocument(fileContent);

            // Create Document entity
            var document = new Document
            {
                FileName = model.File.FileName,
                FileType = model.File.ContentType,
                FileSize = model.File.Length,
                FileContent = fileContent,
                UploadDate = DateTime.UtcNow,
                UploadedById = userId,

                VendorName = extractedData.VendorName,
                InvoiceNumber = extractedData.InvoiceNumber,
                InvoiceDate = extractedData.InvoiceDate,
                TotalAmount = extractedData.TotalAmount,
                VATAmount = extractedData.VATAmount,

                Status = DocumentStatus.Pending,
                CurrentStep = 1,
                ExtractedDataJson = JsonSerializer.Serialize(extractedData)
            };

            // 🔹 Duplicate Detection
            var duplicateCheck = await _duplicateChecker.CheckForDuplicates(document);
            document.IsDuplicate = duplicateCheck.IsDuplicate;
            document.DuplicateDetectionMethod = duplicateCheck.DetectionMethod;

            // Save document
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            // 🔹 Initialize 3-step approval workflow
            for (int step = 1; step <= 3; step++)
            {
                var approval = new ApprovalHistory
                {
                    DocumentId = document.Id,
                    UserId = userId, // placeholder for approvers
                    Step = step,
                    Action = ApprovalAction.Pending,
                    ActionDate = DateTime.UtcNow,
                    Comments = ""
                };
                _context.ApprovalHistories.Add(approval);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Document uploaded successfully!";
            if (document.IsDuplicate)
                TempData["Warning"] = "Duplicate document detected!";

            return RedirectToAction(nameof(Index));
        }

        // ================= VIEW DOCUMENT DETAILS =================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var document = await _context.Documents
                .Include(d => d.UploadedBy)
                .Include(d => d.ApprovalHistories)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (document == null)
                return NotFound();

            return View(document);
        }

        // ================= REPORTS =================
        [HttpGet]
        public async Task<IActionResult> Reports(DateTime? from, DateTime? to)
        {
            var query = _context.Documents.AsQueryable();

            if (from.HasValue)
                query = query.Where(d => d.UploadDate >= from.Value);
            if (to.HasValue)
                query = query.Where(d => d.UploadDate <= to.Value);

            var documents = await query
                .Include(d => d.UploadedBy)
                .Include(d => d.ApprovalHistories)
                .ToListAsync();

            var summary = new ReportSummary
            {
                TotalAmount = documents.Sum(d => d.TotalAmount),
                TotalVAT = documents.Sum(d => d.VATAmount),
                ApprovedCount = documents.Count(d => d.Status == DocumentStatus.Approved),
                PendingCount = documents.Count(d => d.Status == DocumentStatus.Pending),
                RejectedCount = documents.Count(d => d.Status == DocumentStatus.Rejected)
            };

            var model = new ReportViewModel
            {
                Documents = documents,
                Parameters = new ReportParameters { DateFrom = from, DateTo = to },
                Summary = summary
            };

            return View(model);
        }
    }

    // ================= UPLOAD DOCUMENT MODEL =================
    public class UploadDocumentModel
    {
        [Required(ErrorMessage = "Please select a file")]
        public IFormFile File { get; set; }

        [Required(ErrorMessage = "Please select a document type")]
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
