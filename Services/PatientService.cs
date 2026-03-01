using System;
using System.Collections.Generic;
using System.Linq;
using MedicalApp.Models.Domain;
using MedicalApp.Models.ViewModels;
using MedicalApp.Repositories;

namespace MedicalApp.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepo;

        public PatientService(IPatientRepository patientRepo)
        {
            _patientRepo = patientRepo;
        }

        public (List<PatientViewModel> patients, int totalCount) GetPaged(int page, int pageSize, string search, string sortBy)
        {
            var (patients, totalCount) = _patientRepo.GetPaged(page, pageSize, search, sortBy);

            var viewModels = patients.Select(p => new PatientViewModel
            {
                Id = p.Id,
                FullName = p.FullName,
                Age = p.Age,
                Gender = p.Gender,
                BloodGroup = p.BloodGroup,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address,
                City = p.City,
                EmergencyContact = p.EmergencyContact,
                CreatedAt = p.CreatedAt
            }).ToList();

            return (viewModels, totalCount);
        }

        public PatientViewModel GetById(int id)
        {
            var patient = _patientRepo.GetById(id);
            if (patient == null) return null;

            return new PatientViewModel
            {
                Id = patient.Id,
                FullName = patient.FullName,
                DateOfBirth = patient.DateOfBirth,
                Age = patient.Age,
                Gender = patient.Gender,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone,
                Email = patient.Email,
                Address = patient.Address,
                City = patient.City,
                EmergencyContact = patient.EmergencyContact,
                CreatedAt = patient.CreatedAt
            };
        }

        public void Create(PatientViewModel model)
        {
            var patient = new Patient
            {
                FullName = model.FullName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                BloodGroup = model.BloodGroup,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                City = model.City,
                EmergencyContact = model.EmergencyContact,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _patientRepo.Add(patient);
            _patientRepo.SaveChanges();
        }

        public void Update(PatientViewModel model)
        {
            var patient = _patientRepo.GetById(model.Id);
            if (patient == null) return;

            patient.FullName = model.FullName;
            patient.DateOfBirth = model.DateOfBirth;
            patient.Gender = model.Gender;
            patient.BloodGroup = model.BloodGroup;
            patient.Phone = model.Phone;
            patient.Email = model.Email;
            patient.Address = model.Address;
            patient.City = model.City;
            patient.EmergencyContact = model.EmergencyContact;
            patient.UpdatedAt = DateTime.Now;

            _patientRepo.Update(patient);
            _patientRepo.SaveChanges();
        }

        public void Delete(int id)
        {
            var patient = _patientRepo.GetById(id);
            if (patient == null) return;

            patient.IsDeleted = true;
            patient.DeletedAt = DateTime.Now;

            _patientRepo.Update(patient);
            _patientRepo.SaveChanges();
        }

        public int GetTotalCount()
        {
            return _patientRepo.Count(p => !p.IsDeleted);
        }

        public int GetActiveCount()
        {
            return _patientRepo.Count(p => !p.IsDeleted);
        }
    }
}
