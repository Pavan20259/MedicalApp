using System.Collections.Generic;
using MedicalApp.Models.Domain;

namespace MedicalApp.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        (List<Patient> patients, int totalCount) GetPaged(int page, int pageSize, string search, string sortBy);
        List<Patient> GetActivePatients();
    }
}
