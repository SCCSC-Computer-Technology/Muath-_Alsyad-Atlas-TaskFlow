
// App #1 - Atlas TaskFlow
// Sprint 7 - Team Data Context
// Database First - Multiple Team Memberships

using Atlas_TaskFlow_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Atlas_TaskFlow_App.Data
{
    public class TeamDataContext : DbContext
    {
        public TeamDataContext(
            DbContextOptions<TeamDataContext> options)
            : base(options)
        {
        }

        public DbSet<TeamMember> TeamMembers
            => Set<TeamMember>();

        public DbSet<TaskAssignment> TaskAssignments
            => Set<TaskAssignment>();


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // =========================================
            // 1. TEAM MEMBERS
            // =========================================

            modelBuilder.Entity<TeamMember>(entity =>
            {
                entity.ToTable("TeamMembers", "dbo");

                entity.HasKey(m => m.MemberId);

                entity.Property(m => m.MemberId)
                    .ValueGeneratedOnAdd();


                entity.Property(m => m.FullName)
                    .HasMaxLength(100)
                    .IsRequired();


                entity.Property(m => m.Email)
                    .HasMaxLength(256);


                entity.Property(m => m.Role)
                    .HasMaxLength(30)
                    .IsRequired()
                    .HasDefaultValue("Member");


                entity.Property(m => m.IsActive)
                    .HasDefaultValue(true);


                entity.Property(m => m.CreatedAt)
                    .HasDefaultValueSql(
                        "SYSUTCDATETIME()");


                entity.Property(m => m.OwnerUserId)
                    .HasMaxLength(450)
                    .IsRequired();


                // Owner lookup index

                entity.HasIndex(m => m.OwnerUserId);


                // Composite unique index
                // A member can join multiple teams.
                // Duplicate membership in the same
                // team is not allowed.

                entity.HasIndex(m => new
                {
                    m.OwnerUserId,
                    m.Email
                })
                .IsUnique()
                .HasDatabaseName(
                    "UX_TeamMembers_OwnerUserId_Email")
                .HasFilter("[Email] IS NOT NULL");

            });


            // =========================================
            // 2. TASK ASSIGNMENTS
            // =========================================

            modelBuilder.Entity<TaskAssignment>(entity =>
            {
                entity.ToTable(
                    "TaskAssignments",
                    "dbo");


                entity.HasKey(a => a.TaskId);


                entity.Property(a => a.AssignedAt)
                    .HasDefaultValueSql(
                        "SYSUTCDATETIME()");


                entity.HasOne(a => a.Member)
                    .WithMany(m => m.Assignments)
                    .HasForeignKey(a => a.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

            });
        }
    }
}
