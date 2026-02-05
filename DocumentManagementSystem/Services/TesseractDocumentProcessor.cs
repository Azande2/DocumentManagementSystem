using DocumentManagementSystem.Data;
using DocumentManagementSystem.DTOs;
using DocumentManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Tesseract;
using ExtractedData = DocumentManagementSystem.DTOs.ExtractedData;

namespace DocumentManagementSystem.Services
{
    public class TesseractDocumentProcessor : IDocumentProcessor
    {
        private readonly string _tessDataPath;

        public TesseractDocumentProcessor(string tessDataPath)
        {
            _tessDataPath = tessDataPath;
        }

        // ================= AI / OCR Extraction =================
        public async Task<ExtractedData> ProcessDocument(byte[] fileContent)
        {
            return await Task.Run(() =>
            {
                string extractedText = string.Empty;

                using (var ms = new MemoryStream(fileContent))
                using (var bitmap = new Bitmap(ms))
                using (var engine = new TesseractEngine(_tessDataPath, "eng", EngineMode.Default))
                using (var ms2 = new MemoryStream()) // save bitmap to memory as PNG
                {
                    bitmap.Save(ms2, System.Drawing.Imaging.ImageFormat.Png);
                    ms2.Position = 0;

                    using (var pix = Pix.LoadFromMemory(ms2.ToArray()))
                    using (var page = engine.Process(pix))
                    {
                        extractedText = page.GetText(); // page is only used here
                    }
                }

                return ParseInvoiceText(extractedText);
            });
        }

        // ================= DUPLICATE CHECK =================
        public async Task<bool> IsDuplicateAsync(ApplicationDbContext context, ExtractedData extractedData)
        {
            if (extractedData == null)
                return false;

            return await context.Documents.AnyAsync(d =>
                d.InvoiceNumber.ToLower() == extractedData.InvoiceNumber.ToLower() &&
                d.VendorName.ToLower() == extractedData.VendorName.ToLower());
        }

        // ================= SAVE DOCUMENT =================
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
                DuplicateDetectionMethod = isDuplicate ? "Invoice metadata match" : null,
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
                    UserId = uploadedById,
                    Step = step,
                    Action = ApprovalAction.Pending,
                    ActionDate = DateTime.UtcNow,
                    Comments = string.Empty
                });
            }

            await context.SaveChangesAsync();

            return document;
        }

        // ================= SIMPLE PARSER =================
        private ExtractedData ParseInvoiceText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                text = string.Empty;

            return new ExtractedData
            {
                VendorName = ExtractBetween(text, "Vendor:", "\n") ?? "Unknown Vendor",
                InvoiceNumber = ExtractBetween(text, "Invoice No:", "\n") ?? $"INV-{DateTime.UtcNow.Ticks}",
                InvoiceDate = DateTime.TryParse(ExtractBetween(text, "Date:", "\n"), out var dt) ? dt : DateTime.UtcNow,
                TotalAmount = decimal.TryParse(ExtractBetween(text, "Total:", "\n"), out var total) ? total : 0m,
                VATAmount = decimal.TryParse(ExtractBetween(text, "VAT:", "\n"), out var vat) ? vat : 0m
            };
        }

        private string ExtractBetween(string text, string start, string end)
        {
            int startIndex = text.IndexOf(start, StringComparison.OrdinalIgnoreCase);
            if (startIndex == -1) return null;

            startIndex += start.Length;
            int endIndex = text.IndexOf(end, startIndex, StringComparison.OrdinalIgnoreCase);
            if (endIndex == -1) endIndex = text.Length;

            return text[startIndex..endIndex].Trim();
        }
    }
}
