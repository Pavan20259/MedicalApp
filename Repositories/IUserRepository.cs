using MedicalApp.Models.Domain;

namespace MedicalApp.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User FindByUsername(string username);
        bool UsernameExists(string username);
    }
}
