using System.Security.Cryptography;
using System.Text;

namespace DocumentManagementSystem.Models
{
    public static class FileHashHelper
    {
        public static string ComputeFileHash(byte[] fileBytes)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(fileBytes);
            return Convert.ToBase64String(hash);
        }
    }
}
