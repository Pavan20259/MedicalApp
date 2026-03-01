using System;
using System.Data.Entity.Migrations;
using System.Linq;
using MedicalApp.Helpers;
using MedicalApp.Models;
using MedicalApp.Models.Domain;

namespace MedicalApp.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<HospitalDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(HospitalDbContext context)
        {
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                context.Users.Add(new User
                {
                    Username = "admin",
                    PasswordHash = PasswordHasher.Hash("Admin@123"),
                    Role = "Admin",
                    Email = "admin@hospital.com",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                });
            }

            if (!context.Doctors.Any())
            {
                var doctors = new[]
                {
                    new Doctor
                    {
                        FullName = "Dr. Rajesh Kumar",
                        Specialization = "Cardiology",
                        Phone = "9876543210",
                        Email = "rajesh.kumar@hospital.com",
                        ConsultationFee = 500,
                        IsAvailable = true,
                        CreatedAt = DateTime.Now
                    },
                    new Doctor
                    {
                        FullName = "Dr. Priya Sharma",
                        Specialization = "Dermatology",
                        Phone = "9876543211",
                        Email = "priya.sharma@hospital.com",
                        ConsultationFee = 400,
                        IsAvailable = true,
                        CreatedAt = DateTime.Now
                    },
                    new Doctor
                    {
                        FullName = "Dr. Amit Singh",
                        Specialization = "Orthopedics",
                        Phone = "9876543212",
                        Email = "amit.singh@hospital.com",
                        ConsultationFee = 600,
                        IsAvailable = true,
                        CreatedAt = DateTime.Now
                    },
                    new Doctor
                    {
                        FullName = "Dr. Sneha Patel",
                        Specialization = "Pediatrics",
                        Phone = "9876543213",
                        Email = "sneha.patel@hospital.com",
                        ConsultationFee = 450,
                        IsAvailable = true,
                        CreatedAt = DateTime.Now
                    },
                    new Doctor
                    {
                        FullName = "Dr. Vikram Reddy",
                        Specialization = "Neurology",
                        Phone = "9876543214",
                        Email = "vikram.reddy@hospital.com",
                        ConsultationFee = 700,
                        IsAvailable = true,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Doctors.AddRange(doctors);
            }

            context.SaveChanges();

            if (!context.Users.Any(u => u.Role == "Patient"))
            {
                var patientUsers = new[]
                {
                    new User
                    {
                        Username = "john.doe",
                        PasswordHash = PasswordHasher.Hash("Patient@123"),
                        Role = "Patient",
                        Email = "john.doe@email.com",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "jane.smith",
                        PasswordHash = PasswordHasher.Hash("Patient@123"),
                        Role = "Patient",
                        Email = "jane.smith@email.com",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Users.AddRange(patientUsers);
                context.SaveChanges();
            }

            if (!context.Patients.Any())
            {
                var user1 = context.Users.FirstOrDefault(u => u.Username == "john.doe");
                var user2 = context.Users.FirstOrDefault(u => u.Username == "jane.smith");

                var patients = new[]
                {
                    new Models.Domain.Patient
                    {
                        UserId = user1?.Id,
                        FullName = "John Doe",
                        DateOfBirth = new DateTime(1985, 5, 15),
                        Gender = "Male",
                        BloodGroup = "A+",
                        Phone = "9876540001",
                        Email = "john.doe@email.com",
                        Address = "123 Main Street",
                        City = "Mumbai",
                        EmergencyContact = "9876540002",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        UserId = user2?.Id,
                        FullName = "Jane Smith",
                        DateOfBirth = new DateTime(1990, 8, 22),
                        Gender = "Female",
                        BloodGroup = "B+",
                        Phone = "9876540003",
                        Email = "jane.smith@email.com",
                        Address = "456 Park Avenue",
                        City = "Delhi",
                        EmergencyContact = "9876540004",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Robert Johnson",
                        DateOfBirth = new DateTime(1975, 3, 10),
                        Gender = "Male",
                        BloodGroup = "O+",
                        Phone = "9876540005",
                        Email = "robert.j@email.com",
                        Address = "789 Oak Road",
                        City = "Bangalore",
                        EmergencyContact = "9876540006",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Emily Davis",
                        DateOfBirth = new DateTime(1988, 12, 5),
                        Gender = "Female",
                        BloodGroup = "AB+",
                        Phone = "9876540007",
                        Email = "emily.d@email.com",
                        Address = "321 Pine Street",
                        City = "Chennai",
                        EmergencyContact = "9876540008",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Michael Brown",
                        DateOfBirth = new DateTime(1992, 7, 18),
                        Gender = "Male",
                        BloodGroup = "A-",
                        Phone = "9876540009",
                        Email = "michael.b@email.com",
                        Address = "654 Elm Avenue",
                        City = "Hyderabad",
                        EmergencyContact = "9876540010",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Sarah Wilson",
                        DateOfBirth = new DateTime(1983, 11, 25),
                        Gender = "Female",
                        BloodGroup = "O-",
                        Phone = "9876540011",
                        Email = "sarah.w@email.com",
                        Address = "987 Maple Drive",
                        City = "Pune",
                        EmergencyContact = "9876540012",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "David Martinez",
                        DateOfBirth = new DateTime(1979, 4, 30),
                        Gender = "Male",
                        BloodGroup = "B-",
                        Phone = "9876540013",
                        Email = "david.m@email.com",
                        Address = "147 Cedar Lane",
                        City = "Kolkata",
                        EmergencyContact = "9876540014",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Lisa Anderson",
                        DateOfBirth = new DateTime(1995, 9, 12),
                        Gender = "Female",
                        BloodGroup = "AB-",
                        Phone = "9876540015",
                        Email = "lisa.a@email.com",
                        Address = "258 Birch Road",
                        City = "Ahmedabad",
                        EmergencyContact = "9876540016",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "James Taylor",
                        DateOfBirth = new DateTime(1987, 2, 8),
                        Gender = "Male",
                        BloodGroup = "A+",
                        Phone = "9876540017",
                        Email = "james.t@email.com",
                        Address = "369 Willow Street",
                        City = "Jaipur",
                        EmergencyContact = "9876540018",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Models.Domain.Patient
                    {
                        FullName = "Jennifer Lee",
                        DateOfBirth = new DateTime(1991, 6, 20),
                        Gender = "Female",
                        BloodGroup = "O+",
                        Phone = "9876540019",
                        Email = "jennifer.l@email.com",
                        Address = "741 Spruce Avenue",
                        City = "Lucknow",
                        EmergencyContact = "9876540020",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    }
                };

                context.Patients.AddRange(patients);
                context.SaveChanges();
            }

            if (!context.Appointments.Any())
            {
                var today = DateTime.Today;
                var patients = context.Patients.Take(5).ToList();
                var doctors = context.Doctors.Take(3).ToList();

                if (patients.Any() && doctors.Any())
                {
                    var appointments = new[]
                    {
                        new Appointment
                        {
                            PatientId = patients[0].Id,
                            DoctorId = doctors[0].Id,
                            AppointmentDate = today.AddHours(10),
                            Status = "Pending",
                            Symptoms = "Chest pain and shortness of breath",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },
                        new Appointment
                        {
                            PatientId = patients[1].Id,
                            DoctorId = doctors[1].Id,
                            AppointmentDate = today.AddHours(14),
                            Status = "Approved",
                            Symptoms = "Skin rash and itching",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },
                        new Appointment
                        {
                            PatientId = patients[2].Id,
                            DoctorId = doctors[2].Id,
                            AppointmentDate = today.AddDays(1).AddHours(11),
                            Status = "Pending",
                            Symptoms = "Knee pain after sports injury",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        }
                    };

                    context.Appointments.AddRange(appointments);
                    context.SaveChanges();
                }
            }
        }
    }
}
