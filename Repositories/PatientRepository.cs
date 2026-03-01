using System.Collections.Generic;
using System.Linq;
using MedicalApp.Models;
using MedicalApp.Models.Domain;

namespace MedicalApp.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(HospitalDbContext context) : base(context)
        {
        }

        public (List<Patient> patients, int totalCount) GetPaged(int page, int pageSize, string search, string sortBy)
        {
            var query = _dbSet.Where(p => !p.IsDeleted).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(p =>
                    p.FullName.ToLower().Contains(search) ||
                    p.Phone.Contains(search) ||
                    p.BloodGroup.ToLower().Contains(search) ||
                    p.City.ToLower().Contains(search));
            }

            if (sortBy == "Name")
            {
                query = query.OrderBy(p => p.FullName);
            }
            else if (sortBy == "Date")
            {
                query = query.OrderByDescending(p => p.CreatedAt);
            }
            else if (sortBy == "City")
            {
                query = query.OrderBy(p => p.City);
            }
            else
            {
                query = query.OrderBy(p => p.Id);
            }

            int totalCount = query.Count();

            var patients = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (patients, totalCount);
        }

        public List<Patient> GetActivePatients()
        {
            return _dbSet.Where(p => !p.IsDeleted).ToList();
        }
    }
}
