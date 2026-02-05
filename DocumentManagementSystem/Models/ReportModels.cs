using System;
using System.Collections.Generic;

namespace DocumentManagementSystem.Models
{
    // Parameters for filtering reports
    public class ReportParameters
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string VendorName { get; set; }
        public DocumentStatus? Status { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }

    // Summary of a report
    public class ReportSummary
    {
        public decimal TotalAmount { get; set; }
        public decimal TotalVAT { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
    }

    // Full report view model
    public class ReportViewModel
    {
        public List<Document> Documents { get; set; } = new List<Document>();
        public ReportParameters Parameters { get; set; } = new ReportParameters();
        public ReportSummary Summary { get; set; } = new ReportSummary();
    }
}
