using System;
using System.Linq;
using System.Web.Mvc;
using MedicalApp.Filters;
using MedicalApp.Services;
using MedicalApp.Models.ViewModels;
using MedicalApp.Repositories;

namespace MedicalApp.Areas.Patient.Controllers
{
    [JwtAuthorize("Patient")]
    public class DashboardController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IPatientRepository _patientRepo;

        public DashboardController(IPatientService patientService, IAppointmentService appointmentService, IDoctorService doctorService, IPatientRepository patientRepo)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _patientRepo = patientRepo;
        }

        public ActionResult Index()
        {
            var userId = int.Parse(User.Identity.Name);
            var patient = _patientRepo.Find(p => p.UserId == userId).FirstOrDefault();

            if (patient != null)
            {
                ViewBag.PatientName = patient.FullName;
                ViewBag.PatientId = patient.Id;
            }

            return View();
        }

        public JsonResult GetMyStats()
        {
            var userId = int.Parse(User.Identity.Name);
            var patient = _patientRepo.Find(p => p.UserId == userId).FirstOrDefault();

            if (patient == null)
                return Json(new { }, JsonRequestBehavior.AllowGet);

            var appointments = _appointmentService.GetByPatientId(patient.Id);
            var upcoming = _appointmentService.GetUpcomingByPatientId(patient.Id);
            var nextAppointment = upcoming.FirstOrDefault();

            var stats = new
            {
                totalAppointments = appointments.Count,
                upcomingAppointments = upcoming.Count,
                nextAppointmentDate = nextAppointment?.AppointmentDate.ToString("MMM dd, yyyy hh:mm tt")
            };

            return Json(stats, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetTabContent(string tab)
        {
            var userId = int.Parse(User.Identity.Name);
            var patient = _patientRepo.Find(p => p.UserId == userId).FirstOrDefault();

            if (patient == null)
                return Content("Patient not found");

            switch (tab)
            {
                case "appointments":
                    var appointments = _appointmentService.GetByPatientId(patient.Id);
                    return PartialView("_AppointmentsTab", appointments);

                case "history":
                    return PartialView("_MedicalHistoryTab", patient);

                case "prescriptions":
                    return PartialView("_PrescriptionsTab", patient);

                default:
                    return Content("Invalid tab");
            }
        }

        public ActionResult BookAppointment()
        {
            ViewBag.Doctors = new SelectList(_doctorService.GetAvailableDoctors(), "Id", "FullName");
            return View(new AppointmentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BookAppointment(AppointmentViewModel model)
        {
            var userId = int.Parse(User.Identity.Name);
            var patient = _patientRepo.Find(p => p.UserId == userId).FirstOrDefault();

            if (patient == null)
            {
                ModelState.AddModelError("", "Patient profile not found");
                ViewBag.Doctors = new SelectList(_doctorService.GetAvailableDoctors(), "Id", "FullName");
                return View(model);
            }

            model.PatientId = patient.Id;

            if (!ModelState.IsValid)
            {
                ViewBag.Doctors = new SelectList(_doctorService.GetAvailableDoctors(), "Id", "FullName");
                return View(model);
            }

            try
            {
                _appointmentService.Create(model);
                TempData["Success"] = "Appointment booked successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Doctors = new SelectList(_doctorService.GetAvailableDoctors(), "Id", "FullName");
                return View(model);
            }
        }
    }
}
