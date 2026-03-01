using System.Security.Claims;
using MedicalApp.Models.Domain;

namespace MedicalApp.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        ClaimsPrincipal ValidateToken(string token);
        int? GetUserIdFromToken(string token);
        string GetRoleFromToken(string token);
    }
}
