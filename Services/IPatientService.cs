using System.Collections.Generic;
using MedicalApp.Models.Domain;
using MedicalApp.Models.ViewModels;

namespace MedicalApp.Services
{
    public interface IPatientService
    {
        (List<PatientViewModel> patients, int totalCount) GetPaged(int page, int pageSize, string search, string sortBy);
        PatientViewModel GetById(int id);
        void Create(PatientViewModel model);
        void Update(PatientViewModel model);
        void Delete(int id);
        int GetTotalCount();
        int GetActiveCount();
    }
}
