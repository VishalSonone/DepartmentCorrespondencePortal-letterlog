using DeptCorrespondenceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptCorrespondenceSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ✅ DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<InwardLetter> InwardLetters { get; set; }
        public DbSet<OutwardLetter> OutwardLetters { get; set; }
        public DbSet<StaffUpload> StaffUploads { get; set; }
        public DbSet<LetterSequence> LetterSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.InwardLettersCreated)
                .WithOne(l => l.Clerk)
                .HasForeignKey(l => l.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.InwardLettersAssigned)
                .WithOne(l => l.Staff)
                .HasForeignKey(l => l.AssignedTo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.OutwardLettersCreated)
                .WithOne(l => l.Clerk)
                .HasForeignKey(l => l.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.OutwardLettersSent)
                .WithOne(l => l.Staff)
                .HasForeignKey(l => l.SenderStaff)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ Department relationships
            modelBuilder.Entity<Department>()
                .HasMany(d => d.InwardLetters)
                .WithOne(l => l.FromDepartment)
                .HasForeignKey(l => l.FromDeptId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>()
                .HasMany(d => d.OutwardLetters)
                .WithOne(l => l.ToDepartment)
                .HasForeignKey(l => l.ToDeptId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ StaffUploads doesn’t need strict FK to Inward/Outward 
            // because it can point to either, but we enforce UploadedBy
            modelBuilder.Entity<StaffUpload>()
                .HasOne(u => u.User)
                .WithMany()
                .HasForeignKey(su => su.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
