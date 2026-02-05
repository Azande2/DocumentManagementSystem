using DocumentManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Document> Documents { get; set; }
        public DbSet<ApprovalHistory> ApprovalHistories { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Document>()
                .HasIndex(d => d.InvoiceNumber)
                .IsUnique();

            builder.Entity<Document>()
                .Property(d => d.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Document>()
                .Property(d => d.VATAmount)
                .HasColumnType("decimal(18,2)");

            // 🚨 FIX MULTIPLE CASCADE PATHS
            builder.Entity<ApprovalHistory>()
                .HasOne(a => a.Document)
                .WithMany(d => d.ApprovalHistories)
                .HasForeignKey(a => a.DocumentId)
                .OnDelete(DeleteBehavior.Restrict); // 👈 IMPORTANT

            builder.Entity<ApprovalHistory>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict); // 👈 IMPORTANT
        }
    }
}