using System;
using System.Linq;
using System.Web.Mvc;
using MedicalApp.Filters;
using MedicalApp.Services;
using MedicalApp.Models.ViewModels;
using MedicalApp.Models.Domain;
using MedicalApp.Repositories;

namespace MedicalApp.Areas.Admin.Controllers
{
    [JwtAuthorize("Admin")]
    public class DashboardController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;

        public DashboardController(IPatientService patientService, IAppointmentService appointmentService, IDoctorService doctorService)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _doctorService = doctorService;
        }

        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetDashboardStats()
        {
            var stats = new
            {
                totalPatients = _patientService.GetTotalCount(),
                todayAppointments = _appointmentService.GetTodayCount(),
                pendingAppointments = _appointmentService.GetPendingCount(),
                totalDoctors = _doctorService.GetTotalCount()
            };

            return Json(stats, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Patients(int page = 1, int pageSize = 20, string search = "", string sortBy = "Name")
        {
            var (patients, totalCount) = _patientService.GetPaged(page, pageSize, search, sortBy);

            var vm = new PagedPatientViewModel
            {
                Patients = patients,
                CurrentPage = page,
                PageSize = pageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                SearchTerm = search,
                SortBy = sortBy
            };

            if (Request.IsAjaxRequest())
                return PartialView("_PatientListTable", vm);

            return View(vm);
        }

        public ActionResult GetRecentAppointments()
        {
            var appointments = _appointmentService.GetRecentAppointments(10);
            return PartialView("_RecentAppointments", appointments);
        }

        public ActionResult Doctors()
        {
            var doctors = _doctorService.GetAll();
            return View(doctors);
        }

        public ActionResult Appointments()
        {
            var appointments = _appointmentService.GetAll();
            return View(appointments);
        }

        [HttpPost]
        public JsonResult UpdateAppointmentStatus(int id, string status)
        {
            try
            {
                _appointmentService.UpdateStatus(id, status);
                return Json(new { success = true, message = "Status updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult CreatePatient()
        {
            return View(new PatientViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePatient(PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                _patientService.Create(model);
                TempData["Success"] = "Patient created successfully";
                return RedirectToAction("Patients");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public ActionResult EditPatient(int id)
        {
            var patient = _patientService.GetById(id);
            if (patient == null)
                return HttpNotFound();

            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPatient(PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                _patientService.Update(model);
                TempData["Success"] = "Patient updated successfully";
                return RedirectToAction("Patients");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        public JsonResult DeletePatient(int id)
        {
            try
            {
                _patientService.Delete(id);
                return Json(new { success = true, message = "Patient deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Doctor CRUD Actions
        public ActionResult CreateDoctor()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDoctor(Doctor model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var repo = DependencyResolver.Current.GetService<IRepository<Doctor>>();
                model.CreatedAt = DateTime.Now;
                repo.Add(model);
                repo.SaveChanges();
                TempData["Success"] = "Doctor created successfully";
                return RedirectToAction("Doctors");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public ActionResult EditDoctor(int id)
        {
            var doctor = _doctorService.GetById(id);
            if (doctor == null)
                return HttpNotFound();

            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditDoctor(Doctor model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var repo = DependencyResolver.Current.GetService<IRepository<Doctor>>();
                var doctor = repo.GetById(model.Id);
                if (doctor == null)
                    return HttpNotFound();

                doctor.FullName = model.FullName;
                doctor.Specialization = model.Specialization;
                doctor.Phone = model.Phone;
                doctor.Email = model.Email;
                doctor.ConsultationFee = model.ConsultationFee;
                doctor.IsAvailable = model.IsAvailable;

                repo.Update(doctor);
                repo.SaveChanges();

                TempData["Success"] = "Doctor updated successfully";
                return RedirectToAction("Doctors");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        public JsonResult DeleteDoctor(int id)
        {
            try
            {
                var repo = DependencyResolver.Current.GetService<IRepository<Doctor>>();
                var doctor = repo.GetById(id);
                if (doctor != null)
                {
                    repo.Remove(doctor);
                    repo.SaveChanges();
                }
                return Json(new { success = true, message = "Doctor deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
