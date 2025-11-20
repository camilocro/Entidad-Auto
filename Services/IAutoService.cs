using Tec_Web_Entidad.Models;
using Tec_Web_Entidad.Models.DTOS;

namespace Tec_Web_Entidad.Services
{
    public interface IAutoService
    {
        Task<IEnumerable<Auto>> GetAll();
        Task<Auto> GetOne(Guid id);
        Task<Auto> CreateAuto(CreateAutoDto dto);
        Task<Auto> UpdateAuto(UpdateAutoDto dto, Guid id);
        Task DeleteAuto(Guid id);
    }
}