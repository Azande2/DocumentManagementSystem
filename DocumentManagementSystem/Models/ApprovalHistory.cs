using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DocumentManagementSystem.Models
{

    public class ApprovalHistory
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }
        public Document Document { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public ApprovalAction Action { get; set; }
        public DateTime ActionDate { get; set; }
        public string Comments { get; set; }
        public int Step { get; set; }
    }
}