using System.Collections.Generic;
using System.Linq;
using MedicalApp.Models.Domain;
using MedicalApp.Repositories;

namespace MedicalApp.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IRepository<Doctor> _doctorRepo;

        public DoctorService(IRepository<Doctor> doctorRepo)
        {
            _doctorRepo = doctorRepo;
        }

        public List<Doctor> GetAll()
        {
            return _doctorRepo.GetAll().ToList();
        }

        public Doctor GetById(int id)
        {
            return _doctorRepo.GetById(id);
        }

        public int GetTotalCount()
        {
            return _doctorRepo.Count();
        }

        public List<Doctor> GetAvailableDoctors()
        {
            return _doctorRepo.Find(d => d.IsAvailable).ToList();
        }
    }
}
