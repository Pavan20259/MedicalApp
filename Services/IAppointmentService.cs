using System;
using System.Collections.Generic;
using MedicalApp.Models.ViewModels;

namespace MedicalApp.Services
{
    public interface IAppointmentService
    {
        List<AppointmentViewModel> GetAll();
        AppointmentViewModel GetById(int id);
        List<AppointmentViewModel> GetByPatientId(int patientId);
        void Create(AppointmentViewModel model);
        void Update(AppointmentViewModel model);
        void UpdateStatus(int id, string status);
        int GetTodayCount();
        int GetPendingCount();
        List<AppointmentViewModel> GetRecentAppointments(int count = 10);
        List<AppointmentViewModel> GetUpcomingByPatientId(int patientId);
    }
}
