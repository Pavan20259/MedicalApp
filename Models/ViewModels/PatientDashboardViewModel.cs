using System;

namespace MedicalApp.Models.ViewModels
{
    public class PatientDashboardViewModel
    {
        public string PatientName { get; set; }
        public int TotalAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
        public string NextAppointmentDate { get; set; }
        public int TotalMedicalRecords { get; set; }
    }
}
