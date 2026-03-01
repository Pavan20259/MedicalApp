using System.Collections.Generic;
using MedicalApp.Models.Domain;

namespace MedicalApp.Services
{
    public interface IDoctorService
    {
        List<Doctor> GetAll();
        Doctor GetById(int id);
        int GetTotalCount();
        List<Doctor> GetAvailableDoctors();
    }
}
