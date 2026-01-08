using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NADRASystem.Models;

using NADRASystem.Models;
//using NADRASystem.MODELS;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace NADRASystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CitizenModel> Citizens { get; set; }
        public DbSet<DepartmentModel> Departments { get; set; }
        public DbSet<CitizenUpdateRequestModel> CitizenUpdateRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure unique CNIC
            builder.Entity<CitizenModel>()
                .HasIndex(c => c.CNIC)
                .IsUnique();

            // Configure relationships
            builder.Entity<CitizenUpdateRequestModel>()
                .HasOne(r => r.Citizen)
                .WithMany(c => c.UpdateRequests)
                .HasForeignKey(r => r.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CitizenUpdateRequestModel>()
                .HasOne(r => r.Department)
                .WithMany(d => d.UpdateRequests)
                .HasForeignKey(r => r.RequestedByDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Department)
                .WithMany()
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed Departments
            builder.Entity<DepartmentModel>().HasData(
                new DepartmentModel { DepartmentId = 1, DepartmentName = "Union Council", DepartmentType = "Government", IsActive = true },
                new DepartmentModel { DepartmentId = 2, DepartmentName = "National Bank", DepartmentType = "Financial", IsActive = true },
                new DepartmentModel { DepartmentId = 3, DepartmentName = "Police Department", DepartmentType = "Law Enforcement", IsActive = true }
            );
        }
    }
}