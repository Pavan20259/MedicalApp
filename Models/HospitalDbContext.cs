using System.Data.Entity;
using MedicalApp.Models.Domain;

namespace MedicalApp.Models
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext() : base("DefaultConnection")
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AppLog> AppLogs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User-Patient one-to-one relationship
            // Patient already has UserId property, so we just configure the relationship
            modelBuilder.Entity<Patient>()
                .HasOptional(p => p.User)
                .WithOptionalDependent(u => u.Patient)
                .WillCascadeOnDelete(false);

            // Configure foreign key explicitly to use existing UserId column
            modelBuilder.Entity<Patient>()
                .Property(p => p.UserId)
                .HasColumnName("UserId");

            // Username unique constraint
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasMaxLength(100)
                .IsRequired();

            // Create unique index on Username manually in migration if needed
            // modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique(); 
            // Note: HasIndex is not available in EF6, use migrations instead

            modelBuilder.Entity<Appointment>()
                .HasRequired(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Appointment>()
                .HasRequired(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MedicalRecord>()
                .HasRequired(m => m.Patient)
                .WithMany(p => p.MedicalRecords)
                .HasForeignKey(m => m.PatientId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MedicalRecord>()
                .HasRequired(m => m.Doctor)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(m => m.DoctorId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MedicalRecord>()
                .HasOptional(m => m.Appointment)
                .WithMany()
                .HasForeignKey(m => m.AppointmentId);
        }

        public static HospitalDbContext Create()
        {
            return new HospitalDbContext();
        }
    }
}
