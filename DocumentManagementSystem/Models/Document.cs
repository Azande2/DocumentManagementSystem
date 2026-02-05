using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DocumentManagementSystem.Models
{
    // Unique index on InvoiceNumber
    [Index(nameof(InvoiceNumber), IsUnique = true)]
    public class Document
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FileType { get; set; }

        [Required]
        public long FileSize { get; set; }

        [Required]
        public byte[] FileContent { get; set; }

        [Required]
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string UploadedById { get; set; }

        [ForeignKey("UploadedById")]
        public ApplicationUser UploadedBy { get; set; }

        [Required]
        public string VendorName { get; set; }

        [Required]
        public string InvoiceNumber { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal VATAmount { get; set; }

        [Required]
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        [Required]
        public int CurrentStep { get; set; } = 1;

        [Required]
        public bool IsDuplicate { get; set; } = false;

        public string DuplicateDetectionMethod { get; set; }



        public string FileHash { get; set; }

        public string ExtractedDataJson { get; set; } = "{}";

        public ICollection<ApprovalHistory> ApprovalHistories { get; set; } = new List<ApprovalHistory>();
    }

  
    // ================= ENUMS =================
    public enum ApprovalAction
    {
        Pending,   // default initial state
        Approve,
        Reject
    }

    public enum DocumentStatus
    {
        Pending,                  // newly uploaded document
        PendingManagerApproval,   // after reviewer approves
        PendingFinanceApproval,   // after manager approves
        Approved,                 // final approved
        Rejected                  // rejected at any stage
    }


// ================= APPROVAL RESULT =================
public class ApprovalResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DocumentStatus? NewStatus { get; set; }
    }
}
