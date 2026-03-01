using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.Domain
{
    public class AppLog
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Level { get; set; }

        public string Message { get; set; }

        public string Exception { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
