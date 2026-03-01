using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.ViewModels
{
    public class PatientViewModel
    {
        public int Id { get; set; }

        [Required, Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required, Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        public int Age { get; set; }

        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; }

        [Required, Display(Name = "Phone")]
        [Phone]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "City")]
        public string City { get; set; }

        [Display(Name = "Emergency Contact")]
        public string EmergencyContact { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
