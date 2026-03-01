using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalApp.Models.Domain
{
    public class AuditLog
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        [MaxLength(200)]
        public string Action { get; set; }

        [MaxLength(100)]
        public string TableName { get; set; }

        public int? RecordId { get; set; }

        public string OldValues { get; set; }

        public string NewValues { get; set; }

        [MaxLength(50)]
        public string IPAddress { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
