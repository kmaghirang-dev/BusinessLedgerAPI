using Microsoft.EntityFrameworkCore;
using BusinessLedger.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BusinessLedger.Infrastructure.Persistence
{
    public class MyApplicationDbContext(DbContextOptions<MyApplicationDbContext> options) : IdentityDbContext<User>(options)
    {
        internal DbSet<DropDownDetail> DropDownDetails { get; set; }
        internal DbSet<DropDownCategory> DropDownCategories { get; set; }
        internal DbSet<Project> Projects { get; set; }
        internal DbSet<ErrorLog> ErrorLogs { get; set; }
        internal DbSet<MediaLibrary> MediaLibrary { get; set; }
        internal DbSet<BusinessRecord> BusinessRecords { get; set; }
        internal DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DropDownDetail>()
                .HasOne(x => x.DropDownCategory)
                .WithMany(x => x.DropDownDetails)
                .HasForeignKey(x => x.DropDownCategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MediaLibrary>()
                .HasOne(x => x.Category)
                .WithMany(x => x.MediaLibraryCategory)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MediaLibrary>()
                .HasOne(x => x.Status)
                .WithMany(x => x.MediaLibraryStatus)
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Project>()
                .HasOne(x => x.Owner)
                .WithMany(x => x.OwnedProjects)
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DropDownCategory>()
                .HasOne(x => x.ParentDropDownCategory)
                .WithMany()
                .HasForeignKey(x => x.ParentDropDownCategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DropDownDetail>()
                .HasOne(x => x.ParentDropDownDetail)
                .WithMany()
                .HasForeignKey(x => x.ParentDropDownDetailId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BusinessRecord>()
                .HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BusinessRecord>()
                .HasOne(x => x.BusinessCategory)
                .WithMany()
                .HasForeignKey(x => x.BusinessCategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BusinessRecord>()
                .HasIndex(x => new { x.OwnerId, x.Name })
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.BusinessRecord)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.BusinessRecordId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.TransactionType)
                .WithMany()
                .HasForeignKey(x => x.TransactionTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.TransactionCategory)
                .WithMany()
                .HasForeignKey(x => x.TransactionCategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.TransactionStatus)
                .WithMany()
                .HasForeignKey(x => x.TransactionStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasIndex(x => new { x.OwnerId, x.TransactionDate });

            modelBuilder.Entity<Transaction>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Transactions_Amount", "[Amount] > 0");
                });
        }
    }
}
