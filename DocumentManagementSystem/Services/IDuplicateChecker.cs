using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    // ================= DUPLICATE CHECK INTERFACE =================
    public interface IDuplicateChecker
    {
        Task<DuplicateCheckResult> CheckForDuplicates(Document document);
    }

    // ================= DUPLICATE CHECK RESULT =================
    public class DuplicateCheckResult
    {
        public bool IsDuplicate { get; set; }
        public string DetectionMethod { get; set; } = "None"; // Always non-null
    }

    // ================= DUPLICATE CHECKER SERVICE =================
    public class DuplicateChecker : IDuplicateChecker
    {
        private readonly ApplicationDbContext _context;

        public DuplicateChecker(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DuplicateCheckResult> CheckForDuplicates(Document document)
        {
            // Primary duplicate check: InvoiceNumber + VendorName + TotalAmount
            bool isDuplicate = await _context.Documents.AnyAsync(d =>
                d.InvoiceNumber.ToLower() == document.InvoiceNumber.ToLower() &&
                d.VendorName.ToLower() == document.VendorName.ToLower() &&
                d.TotalAmount == document.TotalAmount
            );

            return new DuplicateCheckResult
            {
                IsDuplicate = isDuplicate,
                DetectionMethod = isDuplicate ? "Invoice metadata match" : "None"
            };
        }
    }

    // ================= DOCUMENT PROCESSOR (SAVE DOCUMENT) =================
    public class DocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDuplicateChecker _duplicateChecker;

        public DocumentService(ApplicationDbContext context, IDuplicateChecker duplicateChecker)
        {
            _context = context;
            _duplicateChecker = duplicateChecker;
        }

        public async Task<Document> SaveDocumentAsync(
            byte[] fileContent,
            string fileName,
            string fileType,
            long fileSize,
            string uploadedById,
            Document extractedData // You already have extracted data from Tesseract
        )
        {
            // Create a new document object
            var document = new Document
            {
                FileName = fileName,
                FileType = fileType,
                FileSize = fileSize,
                FileContent = fileContent,
                UploadDate = DateTime.UtcNow,
                UploadedById = uploadedById,

                VendorName = extractedData.VendorName,
                InvoiceNumber = extractedData.InvoiceNumber,
                InvoiceDate = extractedData.InvoiceDate,
                TotalAmount = extractedData.TotalAmount,
                VATAmount = extractedData.VATAmount,

                Status = DocumentStatus.Pending,
                CurrentStep = 1
            };

            // ================= DUPLICATE CHECK =================
            var duplicateResult = await _duplicateChecker.CheckForDuplicates(document);
            document.IsDuplicate = duplicateResult.IsDuplicate;
            document.DuplicateDetectionMethod = duplicateResult.DetectionMethod; // Never null

            // Serialize extracted data
            document.ExtractedDataJson = System.Text.Json.JsonSerializer.Serialize(extractedData);

            // Save document
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            // ================= INITIALIZE 3-STEP APPROVAL WORKFLOW =================
            for (int step = 1; step <= 3; step++)
            {
                _context.ApprovalHistories.Add(new ApprovalHistory
                {
                    DocumentId = document.Id,
                    UserId = uploadedById,
                    Step = step,
                    Action = ApprovalAction.Pending,
                    ActionDate = DateTime.UtcNow,
                    Comments = string.Empty
                });
            }

            await _context.SaveChangesAsync();

            return document;
        }
    }
}
