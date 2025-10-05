using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Models;

namespace AssetManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetAssignment> AssetAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Employee configuration
            builder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Designation).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Asset configuration
            builder.Entity<Asset>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AssetName).IsRequired().HasMaxLength(100);
                entity.Property(a => a.AssetType).IsRequired().HasMaxLength(50);
                entity.Property(a => a.MakeModel).HasMaxLength(100);
                entity.Property(a => a.SerialNumber).HasMaxLength(100);
                entity.Property(a => a.Specifications).HasMaxLength(500);
                entity.HasIndex(a => a.SerialNumber);
            });

            // AssetAssignment configuration
            builder.Entity<AssetAssignment>(entity =>
            {
                entity.HasKey(aa => aa.Id);
                entity.Property(aa => aa.Notes).HasMaxLength(500);
                
                entity.HasOne(aa => aa.Asset)
                    .WithMany(a => a.AssetAssignments)
                    .HasForeignKey(aa => aa.AssetId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(aa => aa.Employee)
                    .WithMany(e => e.AssetAssignments)
                    .HasForeignKey(aa => aa.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            // Seed Employees
            builder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FullName = "John Smith",
                    Department = "IT",
                    Email = "john.smith@company.com",
                    PhoneNumber = "+1-555-0101",
                    Designation = "Software Developer",
                    Status = EmployeeStatus.Active,
                    CreatedDate = DateTime.Now.AddMonths(-6)
                },
                new Employee
                {
                    Id = 2,
                    FullName = "Sarah Johnson",
                    Department = "HR",
                    Email = "sarah.johnson@company.com",
                    PhoneNumber = "+1-555-0102",
                    Designation = "HR Manager",
                    Status = EmployeeStatus.Active,
                    CreatedDate = DateTime.Now.AddMonths(-4)
                },
                new Employee
                {
                    Id = 3,
                    FullName = "Mike Davis",
                    Department = "Finance",
                    Email = "mike.davis@company.com",
                    PhoneNumber = "+1-555-0103",
                    Designation = "Financial Analyst",
                    Status = EmployeeStatus.Active,
                    CreatedDate = DateTime.Now.AddMonths(-3)
                },
                new Employee
                {
                    Id = 4,
                    FullName = "Lisa Wilson",
                    Department = "IT",
                    Email = "lisa.wilson@company.com",
                    PhoneNumber = "+1-555-0104",
                    Designation = "System Administrator",
                    Status = EmployeeStatus.Inactive,
                    CreatedDate = DateTime.Now.AddMonths(-8)
                }
            );

            // Seed Assets
            builder.Entity<Asset>().HasData(
                new Asset
                {
                    Id = 1,
                    AssetName = "Dell Laptop OptiPlex 7090",
                    AssetType = "Laptop",
                    MakeModel = "Dell OptiPlex 7090",
                    SerialNumber = "DL001234",
                    PurchaseDate = DateTime.Now.AddYears(-1),
                    WarrantyExpiryDate = DateTime.Now.AddYears(2),
                    Condition = AssetCondition.Good,
                    Status = AssetStatus.Assigned,
                    IsSpare = false,
                    Specifications = "Intel i7, 16GB RAM, 512GB SSD",
                    CreatedDate = DateTime.Now.AddYears(-1)
                },
                new Asset
                {
                    Id = 2,
                    AssetName = "HP Monitor 24 inch",
                    AssetType = "Monitor",
                    MakeModel = "HP E24 G4",
                    SerialNumber = "HP001456",
                    PurchaseDate = DateTime.Now.AddMonths(-8),
                    WarrantyExpiryDate = DateTime.Now.AddYears(1),
                    Condition = AssetCondition.New,
                    Status = AssetStatus.Available,
                    IsSpare = false,
                    Specifications = "24-inch Full HD, IPS Panel",
                    CreatedDate = DateTime.Now.AddMonths(-8)
                },
                new Asset
                {
                    Id = 3,
                    AssetName = "Wireless Mouse",
                    AssetType = "Peripheral",
                    MakeModel = "Logitech MX Master 3",
                    SerialNumber = "LG003789",
                    PurchaseDate = DateTime.Now.AddMonths(-6),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(18),
                    Condition = AssetCondition.Good,
                    Status = AssetStatus.Available,
                    IsSpare = true,
                    Specifications = "Wireless, Ergonomic Design",
                    CreatedDate = DateTime.Now.AddMonths(-6)
                },
                new Asset
                {
                    Id = 4,
                    AssetName = "MacBook Pro M2",
                    AssetType = "Laptop",
                    MakeModel = "Apple MacBook Pro 14-inch",
                    SerialNumber = "AP004512",
                    PurchaseDate = DateTime.Now.AddMonths(-3),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(21),
                    Condition = AssetCondition.New,
                    Status = AssetStatus.UnderRepair,
                    IsSpare = false,
                    Specifications = "M2 Chip, 16GB RAM, 1TB SSD",
                    CreatedDate = DateTime.Now.AddMonths(-3)
                },
                new Asset
                {
                    Id = 5,
                    AssetName = "Office Chair",
                    AssetType = "Furniture",
                    MakeModel = "Herman Miller Aeron",
                    SerialNumber = "HM005678",
                    PurchaseDate = DateTime.Now.AddYears(-2),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(-6),
                    Condition = AssetCondition.NeedsRepair,
                    Status = AssetStatus.Retired,
                    IsSpare = false,
                    Specifications = "Ergonomic, Mesh Back, Size B",
                    CreatedDate = DateTime.Now.AddYears(-2)
                }
            );

            // Seed Asset Assignments
            builder.Entity<AssetAssignment>().HasData(
                new AssetAssignment
                {
                    Id = 1,
                    AssetId = 1,
                    EmployeeId = 1,
                    AssignedDate = DateTime.Now.AddMonths(-2),
                    ReturnedDate = null,
                    Notes = "Primary work laptop for development tasks",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-2)
                },
                new AssetAssignment
                {
                    Id = 2,
                    AssetId = 4,
                    EmployeeId = 2,
                    AssignedDate = DateTime.Now.AddMonths(-1),
                    ReturnedDate = DateTime.Now.AddDays(-5),
                    Notes = "Temporary assignment for project work",
                    IsActive = false,
                    CreatedDate = DateTime.Now.AddMonths(-1)
                }
            );
        }
    }
}