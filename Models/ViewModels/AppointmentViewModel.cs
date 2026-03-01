using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.ViewModels
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        public string PatientName { get; set; }

        [Required]
        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        [Required]
        [Display(Name = "Appointment Date")]
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; }

        [Display(Name = "Symptoms")]
        public string Symptoms { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
