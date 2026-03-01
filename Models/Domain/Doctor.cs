using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.Domain
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; }

        [MaxLength(100)]
        public string Specialization { get; set; }

        [MaxLength(15)]
        public string Phone { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        public bool IsAvailable { get; set; } = true;

        public decimal? ConsultationFee { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}
