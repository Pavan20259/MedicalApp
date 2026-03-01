using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.Domain
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        public int? AppointmentId { get; set; }

        [Required]
        public DateTime VisitDate { get; set; }

        [MaxLength(500)]
        public string Diagnosis { get; set; }

        [MaxLength(1000)]
        public string Prescription { get; set; }

        [MaxLength(500)]
        public string LabTests { get; set; }

        public DateTime? FollowUpDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
        public virtual Appointment Appointment { get; set; }
    }
}
