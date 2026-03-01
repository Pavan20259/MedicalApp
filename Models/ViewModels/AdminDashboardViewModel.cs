namespace MedicalApp.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TodayAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public int TotalDoctors { get; set; }
        public int ActivePatients { get; set; }
        public int CompletedAppointmentsToday { get; set; }
    }
}
