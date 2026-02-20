using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Parent> Parents { get; set; }
        public DbSet<Child> Children { get; set; }
        public DbSet<Vaccine> Vaccines { get; set; }
        public DbSet<ChildVaccineSchedule> ChildVaccineSchedules { get; set; }
        public DbSet<Measurement> Measurements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Parent configuration
            modelBuilder.Entity<Parent>(entity =>
            {
                entity.HasKey(p => p.ParentId);
                entity.HasIndex(p => p.Email).IsUnique();
                entity.Property(p => p.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(p => p.LastName).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Email).IsRequired().HasMaxLength(100);
                entity.Property(p => p.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(p => p.PasswordHash).IsRequired().HasMaxLength(256);
            });

            // Child configuration
            modelBuilder.Entity<Child>(entity =>
            {
                entity.HasKey(c => c.ChildId);
                entity.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(c => c.LastName).IsRequired().HasMaxLength(50);
                entity.Property(c => c.BirthDate).IsRequired();
                entity.Property(c => c.Gender).IsRequired();

                entity.HasOne(c => c.Parent)
                      .WithMany(p => p.Children)
                      .HasForeignKey(c => c.ParentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Vaccine configuration
            modelBuilder.Entity<Vaccine>(entity =>
            {
                entity.HasKey(v => v.VaccineId);
                entity.Property(v => v.VaccineName).IsRequired().HasMaxLength(100);
                entity.Property(v => v.Description).HasMaxLength(500);
                entity.Property(v => v.SideEffects).HasMaxLength(500);
            });

            // ChildVaccineSchedule configuration
            modelBuilder.Entity<ChildVaccineSchedule>(entity =>
            {
                entity.HasKey(cvs => cvs.Id);
                entity.Property(cvs => cvs.DoseNumber).IsRequired();
                entity.Property(cvs => cvs.DueDate).IsRequired();
                entity.Property(cvs => cvs.Status).IsRequired();

                entity.HasOne(cvs => cvs.Child)
                      .WithMany(c => c.ChildVaccineSchedules)
                      .HasForeignKey(cvs => cvs.ChildId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cvs => cvs.Vaccine)
                      .WithMany(v => v.ChildVaccineSchedules)
                      .HasForeignKey(cvs => cvs.VaccineId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(cvs => new { cvs.ChildId, cvs.VaccineId, cvs.DoseNumber })
                      .IsUnique();
            });

            // Measurement configuration
            modelBuilder.Entity<Measurement>(entity =>
            {
                entity.HasKey(m => m.MeasurementId);
                entity.Property(m => m.Weight).IsRequired().HasColumnType("decimal(5,2)");
                entity.Property(m => m.Height).IsRequired().HasColumnType("decimal(5,2)");
                entity.Property(m => m.Date).IsRequired();

                entity.HasOne(m => m.Child)
                      .WithMany(c => c.Measurements)
                      .HasForeignKey(m => m.ChildId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
