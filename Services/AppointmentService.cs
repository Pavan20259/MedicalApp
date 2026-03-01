using System;
using System.Collections.Generic;
using System.Linq;
using MedicalApp.Models.Domain;
using MedicalApp.Models.ViewModels;
using MedicalApp.Repositories;

namespace MedicalApp.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IRepository<Appointment> _appointmentRepo;

        public AppointmentService(IRepository<Appointment> appointmentRepo)
        {
            _appointmentRepo = appointmentRepo;
        }

        public List<AppointmentViewModel> GetAll()
        {
            return _appointmentRepo.GetAll()
                .Select(a => MapToViewModel(a))
                .ToList();
        }

        public AppointmentViewModel GetById(int id)
        {
            var appointment = _appointmentRepo.GetById(id);
            return appointment != null ? MapToViewModel(appointment) : null;
        }

        public List<AppointmentViewModel> GetByPatientId(int patientId)
        {
            return _appointmentRepo.Find(a => a.PatientId == patientId)
                .Select(a => MapToViewModel(a))
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();
        }

        public void Create(AppointmentViewModel model)
        {
            var appointment = new Appointment
            {
                PatientId = model.PatientId,
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate,
                Symptoms = model.Symptoms,
                Notes = model.Notes,
                Status = "Pending",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _appointmentRepo.Add(appointment);
            _appointmentRepo.SaveChanges();
        }

        public void Update(AppointmentViewModel model)
        {
            var appointment = _appointmentRepo.GetById(model.Id);
            if (appointment == null) return;

            appointment.AppointmentDate = model.AppointmentDate;
            appointment.Symptoms = model.Symptoms;
            appointment.Notes = model.Notes;
            appointment.UpdatedAt = DateTime.Now;

            _appointmentRepo.Update(appointment);
            _appointmentRepo.SaveChanges();
        }

        public void UpdateStatus(int id, string status)
        {
            var appointment = _appointmentRepo.GetById(id);
            if (appointment == null) return;

            appointment.Status = status;
            appointment.UpdatedAt = DateTime.Now;

            _appointmentRepo.Update(appointment);
            _appointmentRepo.SaveChanges();
        }

        public int GetTodayCount()
        {
            var today = DateTime.Today;
            return _appointmentRepo.Count(a => 
                a.AppointmentDate.Year == today.Year &&
                a.AppointmentDate.Month == today.Month &&
                a.AppointmentDate.Day == today.Day);
        }

        public int GetPendingCount()
        {
            return _appointmentRepo.Count(a => a.Status == "Pending");
        }

        public List<AppointmentViewModel> GetRecentAppointments(int count = 10)
        {
            return _appointmentRepo.GetAll()
                .OrderByDescending(a => a.CreatedAt)
                .Take(count)
                .Select(a => MapToViewModel(a))
                .ToList();
        }

        public List<AppointmentViewModel> GetUpcomingByPatientId(int patientId)
        {
            var now = DateTime.Now;
            return _appointmentRepo.Find(a => a.PatientId == patientId && a.AppointmentDate > now)
                .Select(a => MapToViewModel(a))
                .OrderBy(a => a.AppointmentDate)
                .ToList();
        }

        private AppointmentViewModel MapToViewModel(Appointment a)
        {
            return new AppointmentViewModel
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient?.FullName ?? "",
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor?.FullName ?? "",
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                Symptoms = a.Symptoms,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            };
        }
    }
}
