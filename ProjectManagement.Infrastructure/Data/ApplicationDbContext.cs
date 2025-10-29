using Microsoft.EntityFrameworkCore;
using ProjectManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ProjectUser> ProjectUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Project configuration
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Description)
                    .HasMaxLength(500);

                entity.Property(p => p.Budget)
                    .HasColumnType("decimal(18,2)");

                entity.Property(p => p.Status)
                    .HasConversion<int>();

                // Indexes for query optimization
                entity.HasIndex(p => p.Status)
                    .HasDatabaseName("IX_Projects_Status");

                entity.HasIndex(p => p.StartDate)
                    .HasDatabaseName("IX_Projects_StartDate");

                entity.HasIndex(p => new { p.Status, p.StartDate })
                    .HasDatabaseName("IX_Projects_Status_StartDate");
            });

            // Task configuration
            modelBuilder.Entity<ProjectTask>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(t => t.Description)
                    .HasMaxLength(500);

                entity.Property(t => t.Status)
                    .HasConversion<int>();

                entity.Property(t => t.Priority)
                    .HasConversion<int>();

                // Relationships with optimized delete behavior
                entity.HasOne(t => t.Project)
                    .WithMany(p => p.Tasks)
                    .HasForeignKey(t => t.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(t => t.User)
                    .WithMany(u => u.Tasks)
                    .HasForeignKey(t => t.AssignedTo)
                    .OnDelete(DeleteBehavior.Restrict);

                // Comprehensive indexing for performance
                entity.HasIndex(t => t.Status)
                    .HasDatabaseName("IX_Tasks_Status");

                entity.HasIndex(t => t.Priority)
                    .HasDatabaseName("IX_Tasks_Priority");

                entity.HasIndex(t => t.DueDate)
                    .HasDatabaseName("IX_Tasks_DueDate");

                entity.HasIndex(t => new { t.ProjectId, t.Status })
                    .HasDatabaseName("IX_Tasks_ProjectId_Status");

                entity.HasIndex(t => new { t.AssignedTo, t.Status })
                    .HasDatabaseName("IX_Tasks_AssignedTo_Status");
            });

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.Role)
                    .HasConversion<int>();

                // Unique constraints
                entity.HasIndex(u => u.Username)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Username");

                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");
            });

            // ProjectUser many-to-many configuration
            modelBuilder.Entity<ProjectUser>(entity =>
            {
                entity.HasKey(pu => new { pu.ProjectId, pu.UserId });

                entity.HasOne(pu => pu.Project)
                    .WithMany(p => p.ProjectUsers)
                    .HasForeignKey(pu => pu.ProjectId);

                entity.HasOne(pu => pu.User)
                    .WithMany(u => u.ProjectUsers)
                    .HasForeignKey(pu => pu.UserId);

                // Index for user-based queries
                entity.HasIndex(pu => pu.UserId)
                    .HasDatabaseName("IX_ProjectUsers_UserId");
            });
        }
    }
}
