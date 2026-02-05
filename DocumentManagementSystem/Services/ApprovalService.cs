using DocumentManagementSystem.Data;
using DocumentManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApprovalService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ApprovalResult> ProcessApproval(int documentId, string userId, ApprovalAction action)
        {
            var document = await _context.Documents.FindAsync(documentId);
            var user = await _userManager.FindByIdAsync(userId);

            if (document == null || user == null)
            {
                return new ApprovalResult { Success = false, Message = "Invalid document or user." };
            }

            var history = new ApprovalHistory
            {
                DocumentId = documentId,
                UserId = userId,
                Action = action,
                ActionDate = DateTime.UtcNow,
                Step = document.CurrentStep
            };

            _context.ApprovalHistories.Add(history);

            switch (document.CurrentStep)
            {
                case 1 when await _userManager.IsInRoleAsync(user, "Reviewer"):
                    document.Status = action == ApprovalAction.Approve
                        ? DocumentStatus.PendingManagerApproval
                        : DocumentStatus.Rejected;
                    document.CurrentStep++;
                    break;

                case 2 when await _userManager.IsInRoleAsync(user, "Manager"):
                    document.Status = action == ApprovalAction.Approve
                        ? DocumentStatus.PendingFinanceApproval
                        : DocumentStatus.Rejected;
                    document.CurrentStep++;
                    break;

                case 3 when await _userManager.IsInRoleAsync(user, "Finance"):
                    document.Status = action == ApprovalAction.Approve
                        ? DocumentStatus.Approved
                        : DocumentStatus.Rejected;
                    break;

                default:
                    return new ApprovalResult
                    {
                        Success = false,
                        Message = "Invalid approval step or role."
                    };
            }

            await _context.SaveChangesAsync();
            return new ApprovalResult
            {
                Success = true,
                NewStatus = document.Status
            };
        }
    }
}