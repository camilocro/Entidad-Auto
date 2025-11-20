using Tec_Web_Entidad.Models;

namespace Tec_Web_Entidad.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAddress(string email);
        Task<User?> GetByRefreshToken(string refreshToken);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}