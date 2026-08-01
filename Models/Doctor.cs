using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        // الاسم المطابق لملف الـ ApplicationDbContext
        public string ImageUrl { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Appointment>? Appointments { get; set; }
    }
}