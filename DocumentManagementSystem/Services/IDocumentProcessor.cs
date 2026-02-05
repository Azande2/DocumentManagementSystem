using DocumentManagementSystem.Data;
using DocumentManagementSystem.DTOs;
using DocumentManagementSystem.Models;
using ExtractedData = DocumentManagementSystem.DTOs.ExtractedData;

namespace DocumentManagementSystem.Services
{
    public interface IDocumentProcessor
    {
        // Returns ExtractedData from DTOs namespace
        Task<ExtractedData> ProcessDocument(byte[] fileContent);

        Task<bool> IsDuplicateAsync(ApplicationDbContext context, ExtractedData extractedData);

        Task<Document> SaveDocumentAsync(
            ApplicationDbContext context,
            byte[] fileContent,
            string fileName,
            string fileType,
            long fileSize,
            string uploadedById
        );
    }
}
