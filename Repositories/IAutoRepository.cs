using Tec_Web_Entidad.Models;

namespace Tec_Web_Entidad.Repositories
{
    public interface IAutoRepository
    {
        Task<IEnumerable<Auto>> GetAll();
        Task<Auto?> GetOne(Guid id);
        Task Add(Auto auto);
        Task Update(Auto auto);
        Task Delete(Auto auto);
    }
}