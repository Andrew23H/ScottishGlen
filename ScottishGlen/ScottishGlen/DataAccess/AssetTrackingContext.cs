using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

namespace ScottishGlen.DataAccess
{
    //This class will manage the database tables
    public class AssetTrackingContext : DbContext
    {
        public AssetTrackingContext(DbContextOptions<AssetTrackingContext> options) : base(options) { }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<SoftwareAsset> SoftwareAssets { get; set; }
        public DbSet<AssetSoftwareLink> AssetSoftwareLinks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Asset>().ToTable("CMP307_ScottishGlenAssets");
            modelBuilder.Entity<Employee>().ToTable("CMP307_ScottishGlenEmployees");
            modelBuilder.Entity<Department>().ToTable("CMP307_ScottishGlenDepartments");
            modelBuilder.Entity<SoftwareAsset>().ToTable("CMP307_ScottishGlenSoftwareAssets");
            modelBuilder.Entity<AssetSoftwareLink>().ToTable("CMP307_ScottishGlenAssetSoftwareLinks");

            //https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many was used for this.
            // an employee can have multiple assets
            modelBuilder.Entity<Asset>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(a => a.EmployeeId);

            // a department can have multiple employees
            modelBuilder.Entity<Employee>()
                .HasOne<Department>()
                .WithMany()
                .HasForeignKey(e => e.DepartmentId);

            // this the primary key for the hardware and software assetr link
            modelBuilder.Entity<AssetSoftwareLink>()
                .HasKey(link => new { link.AssetId, link.SoftwareAssetId });

            modelBuilder.Entity<AssetSoftwareLink>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(link => link.AssetId);

            modelBuilder.Entity<AssetSoftwareLink>()
                .HasOne<SoftwareAsset>()
                .WithMany()
                .HasForeignKey(link => link.SoftwareAssetId);

            // the five departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "Finance" },
                new Department { DepartmentId = 2, DepartmentName = "Human Resources" },
                new Department { DepartmentId = 3, DepartmentName = "Operations" },
                new Department { DepartmentId = 4, DepartmentName = "Sales" },
                new Department { DepartmentId = 5, DepartmentName = "Information Technology" }
                );

        }
    }
}
