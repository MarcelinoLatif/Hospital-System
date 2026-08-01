using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المريض مطلوب")]
        public string PatientName { get; set; } = string.Empty;

        // ربط الاسم القديم في الداتابيز (Date) بالخاصية في الكود
        [Column("Date")]
        [Required(ErrorMessage = "تاريخ الحجز مطلوب")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        // ربط الاسم القديم في الداتابيز (Time) بالخاصية في الكود
        [Column("Time")]
        [Required(ErrorMessage = "وقت الحجز مطلوب")]
        [DataType(DataType.Time)]
        public TimeSpan AppointmentTime { get; set; }

        // Foreign Key
        public int DoctorId { get; set; }

        // Navigation Property
        public Doctor? Doctor { get; set; }
    }
}