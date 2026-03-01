using System.Linq;
using MedicalApp.Models;
using MedicalApp.Models.Domain;

namespace MedicalApp.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(HospitalDbContext context) : base(context)
        {
        }

        public User FindByUsername(string username)
        {
            return _dbSet.FirstOrDefault(u => u.Username == username);
        }

        public bool UsernameExists(string username)
        {
            return _dbSet.Any(u => u.Username == username);
        }
    }
}
