using ClosedXML.Excel;
using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using System.Linq;

// Alias to resolve ambiguity
using DocFlowDocument = DocumentManagementSystem.Models.Document;
using QuestPDFDocument = QuestPDF.Fluent.Document;

namespace DocumentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Finance")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= Index / Filter =================
        public IActionResult Index(string vendorName = null, DocumentStatus? status = null)
        {
            var query = _context.Set<DocFlowDocument>().AsQueryable();

            if (!string.IsNullOrEmpty(vendorName))
                query = query.Where(d => d.VendorName.Contains(vendorName));

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var vm = new ReportViewModel
            {
                Documents = query.ToList(),
                Parameters = new ReportParameters
                {
                    VendorName = vendorName,
                    Status = status
                }
            };

            return View(vm);
        }

        // ================= Export PDF =================
        public IActionResult ExportPdf(string vendorName, DocumentStatus? status)
        {
            // Add this check at the beginning of the PDF export method
            if (QuestPDF.Settings.License == LicenseType.Community)
            {
                // Already set, no action needed
            }

            var query = _context.Set<DocFlowDocument>().AsQueryable();

            if (!string.IsNullOrEmpty(vendorName))
                query = query.Where(d => d.VendorName.Contains(vendorName));

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var documents = query.ToList();

            var pdf = QuestPDFDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("Documents Report")
                        .Bold()
                        .FontSize(16)
                        .AlignCenter();

                    page.Content()
                        .PaddingVertical(10)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Invoice Number
                                columns.RelativeColumn(3); // Vendor
                                columns.RelativeColumn(2); // Date
                                columns.RelativeColumn(2); // Amount
                                columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Invoice #").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Vendor").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Date").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Amount").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Status").Bold();
                            });

                            foreach (var doc in documents)
                            {
                                table.Cell().Padding(5).Text(doc.InvoiceNumber);
                                table.Cell().Padding(5).Text(doc.VendorName);
                                table.Cell().Padding(5).Text(doc.InvoiceDate.ToShortDateString());
                                table.Cell().Padding(5).Text(doc.TotalAmount.ToString("C"));
                                table.Cell().Padding(5).Text(doc.Status.ToString());
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated on: ").Bold();
                            text.Span($"{DateTime.Now:yyyy-MM-dd HH:mm}");
                        });
                });
            });

            return File(
                pdf.GeneratePdf(),
                "application/pdf",
                $"Documents_Report_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // ================= Export Excel =================
        public IActionResult ExportExcel(string vendorName, DocumentStatus? status)
        {
            var query = _context.Set<DocFlowDocument>().AsQueryable();

            if (!string.IsNullOrEmpty(vendorName))
                query = query.Where(d => d.VendorName.Contains(vendorName));

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var documents = query.ToList();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Documents Report");

            // Headers
            ws.Cell(1, 1).Value = "Invoice #";
            ws.Cell(1, 2).Value = "Vendor";
            ws.Cell(1, 3).Value = "Date";
            ws.Cell(1, 4).Value = "Amount";
            ws.Cell(1, 5).Value = "Status";

            // Data
            for (int i = 0; i < documents.Count; i++)
            {
                var doc = documents[i];
                ws.Cell(i + 2, 1).Value = doc.InvoiceNumber;
                ws.Cell(i + 2, 2).Value = doc.VendorName;
                ws.Cell(i + 2, 3).Value = doc.InvoiceDate.ToShortDateString();
                ws.Cell(i + 2, 4).Value = doc.TotalAmount;
                ws.Cell(i + 2, 5).Value = doc.Status.ToString();
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Documents_Report_{DateTime.Now:yyyyMMdd}.xlsx");
        }
    }
}