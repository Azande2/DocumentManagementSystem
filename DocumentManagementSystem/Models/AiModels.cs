using System;
using System.Collections.Generic;
namespace DocumentManagementSystem.Models
{
        public class ExtractedData
        {
            public string VendorName { get; set; }
            public string InvoiceNumber { get; set; }
            public DateTime InvoiceDate { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal VATAmount { get; set; }
        }

        public class DocumentInsights
        {
            public List<SpendingTrend> SpendingTrends { get; set; }
            public List<VendorAnalysis> VendorAnalysis { get; set; }
            public List<Anomaly> Anomalies { get; set; }
            public List<string> Recommendations { get; set; }
        }

        public class SpendingTrend
        {
            public string Period { get; set; }
            public decimal TotalAmount { get; set; }
            public int Count { get; set; }
        }

        public class VendorAnalysis
        {
            public string VendorName { get; set; }
            public decimal TotalSpent { get; set; }
            public int DocumentCount { get; set; }
        }

        public class Anomaly
        {
            public string Description { get; set; }
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
        }
    }