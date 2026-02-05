using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace DocumentManagementSystem.Services
{
    // ================= DUPLICATE CHECK INTERFACE =================
    public interface IDuplicateChecker
    {
        Task<DuplicateCheckResult> CheckForDuplicates(Document document);
    }

    // ================= RESULT =================
    public class DuplicateCheckResult
    {
        public bool IsDuplicate { get; set; }
        public string DetectionMethod { get; set; } = "None";
    }

    // ================= SERVICE =================
    public class DuplicateChecker : IDuplicateChecker
    {
        private readonly ApplicationDbContext _context;

        public DuplicateChecker(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DuplicateCheckResult> CheckForDuplicates(Document document)
        {
            // 🔹 SAFETY CHECKS
            if (string.IsNullOrWhiteSpace(document.InvoiceNumber) ||
                string.IsNullOrWhiteSpace(document.VendorName))
            {
                return new DuplicateCheckResult
                {
                    IsDuplicate = false,
                    DetectionMethod = "Insufficient data"
                };
            }

            // 🔹 FILE HASH CHECK (STRONGEST)
            string fileHash = ComputeHash(document.FileContent);

            bool hashExists = await _context.Documents
                .AnyAsync(d => d.FileHash == fileHash);

            if (hashExists)
            {
                return new DuplicateCheckResult
                {
                    IsDuplicate = true,
                    DetectionMethod = "File content (hash) match"
                };
            }

            // 🔹 METADATA CHECK
            bool metadataExists = await _context.Documents.AnyAsync(d =>
                d.InvoiceNumber.ToLower() == document.InvoiceNumber.ToLower() &&
                d.VendorName.ToLower() == document.VendorName.ToLower() &&
                d.TotalAmount == document.TotalAmount
            );

            if (metadataExists)
            {
                return new DuplicateCheckResult
                {
                    IsDuplicate = true,
                    DetectionMethod = "Invoice number + vendor + amount"
                };
            }

            return new DuplicateCheckResult
            {
                IsDuplicate = false,
                DetectionMethod = "None"
            };
        }

        // ================= HASH HELPER =================
        private static string ComputeHash(byte[] fileBytes)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(fileBytes));
        }
    }
}
