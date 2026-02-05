using DocumentManagementSystem.Models;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public interface IApprovalService
    {
        Task<ApprovalResult> ProcessApproval(int documentId, string userId, ApprovalAction action);
    }
}