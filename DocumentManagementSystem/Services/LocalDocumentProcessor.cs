using DocumentManagementSystem.Data;
using DocumentManagementSystem.DTOs;
using DocumentManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using ExtractedData = DocumentManagementSystem.DTOs.ExtractedData;

namespace DocumentManagementSystem.Services
{
    public class LocalDocumentProcessor : IDocumentProcessor
    {
        /// <summary>
        /// Simulate AI / OCR extraction
        /// </summary>
        public async Task<ExtractedData> ProcessDocument(byte[] fileContent)
        {
            await Task.Delay(300); // simulate processing

            // Return fake extracted data for now
            return new ExtractedData
            {
                VendorName = "Local Test Vendor",
                InvoiceNumber = $"INV-{DateTime.UtcNow.Ticks}",
                InvoiceDate = DateTime.UtcNow.Date,
                TotalAmount = 1000m,
                VATAmount = 150m
            };
        }

        /// <summary>
        /// Check if document is duplicate
        /// </summary>
        public async Task<bool> IsDuplicateAsync(ApplicationDbContext context, ExtractedData extractedData)
        {
            return await context.Documents
                .AnyAsync(d =>
                    d.VendorName.ToLower() == extractedData.VendorName.ToLower() &&
                    d.InvoiceNumber.ToLower() == extractedData.InvoiceNumber.ToLower());
        }

        /// <summary>
        /// Save document to database and initialize approval workflow
        /// </summary>
        public async Task<Document> SaveDocumentAsync(
            ApplicationDbContext context,
            byte[] fileContent,
            string fileName,
            string fileType,
            long fileSize,
            string uploadedById)
        {
            var extractedData = await ProcessDocument(fileContent);
            bool isDuplicate = await IsDuplicateAsync(context, extractedData);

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
                CurrentStep = 1,
                IsDuplicate = isDuplicate,
                DuplicateDetectionMethod = "Vendor + InvoiceNumber",
                ExtractedDataJson = JsonSerializer.Serialize(extractedData)
            };

            context.Documents.Add(document);
            await context.SaveChangesAsync();

            // Initialize 3-step approval workflow
            for (int step = 1; step <= 3; step++)
            {
                context.ApprovalHistories.Add(new ApprovalHistory
                {
                    DocumentId = document.Id,
                    UserId = uploadedById, // assign real approver later
                    Step = step,
                    Action = ApprovalAction.Pending,
                    ActionDate = DateTime.UtcNow,
                    Comments = ""
                });
            }

            await context.SaveChangesAsync();
            return document;
        }
    }
}
