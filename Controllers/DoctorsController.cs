using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Doctors (عرض الأطباء + الفلترة + الـ Pagination)
        public async Task<IActionResult> Index(string searchName, string specialization, int page = 1)
        {
            // عرض 3 أطباء فقط في كل صفحة لتطبيق الـ Pagination زي المطلوب بالضبط
            int pageSize = 3;

            var query = _context.Doctors.AsQueryable();

            // تطبيق الفلترة (Filtering)
            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(d => d.Name.Contains(searchName));
            }

            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(d => d.Specialization.Contains(specialization));
            }

            // حساب إجمالي عدد الأطباء المطابقين للبحث
            int totalDoctors = await query.CountAsync();

            // تطبيق الـ Pagination
            var doctors = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // إرسال قيم الصفحة والبحث للـ View لتمريرها للأزرار
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalDoctors / pageSize);
            ViewBag.SearchName = searchName;
            ViewBag.Specialization = specialization;

            return View(doctors);
        }

        // 2. GET: Doctors/Book/5 (عرض صفحة الحجز لطبيب معين)
        public async Task<IActionResult> Book(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Doctor = doctor;
            return View();
        }

        // 3. POST: Doctors/Book (حفظ موعد الحجز الجديد)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(Appointment appointment)
        {
            // مسح الـ Doctor Navigation لتجنب أخطاء الـ Validation
            ModelState.Remove("Doctor");

            // تصفير الـ Id لضمان الـ Auto-Increment في Database
            appointment.Id = 0;

            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                // التوجيه لصفحة عرض جدول الحجوزات بعد النجاح
                return RedirectToAction("Index", "Appointments");
            }

            // في حال وجود مشكلة في الـ Validation نعيد تحميل بيانات الطبيب
            var doctor = await _context.Doctors.FindAsync(appointment.DoctorId);
            ViewBag.Doctor = doctor;
            return View(appointment);
        }
    }
}