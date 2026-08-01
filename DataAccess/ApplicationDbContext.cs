using Microsoft.EntityFrameworkCore;
using HospitalSystem.Models;

namespace HospitalSystem.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Data Seeding للاطباء الـ 6 بالصور بتاعتهم
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "د. أحمد سامي", Specialization = "Cardiology", ImageUrl = "/images/doctor1.jpg" },
            new Doctor { Id = 2, Name = "د. خالد منصور", Specialization = "Neurology", ImageUrl = "/images/doctor2.jpg" },
            new Doctor { Id = 3, Name = "د. طارق محمود", Specialization = "Orthopedics", ImageUrl = "/images/doctor3.jpg" },
            new Doctor { Id = 4, Name = "د. عمر شريف", Specialization = "Pediatrics", ImageUrl = "/images/doctor4.jpg" },
            new Doctor { Id = 5, Name = "د. يوسف إبراهيم", Specialization = "Dermatology", ImageUrl = "/images/doctor5.jpg" },
            new Doctor { Id = 6, Name = "د. مصطفى كامل", Specialization = "General Surgery", ImageUrl = "/images/doctor6.jpg" }
        );
    }
}