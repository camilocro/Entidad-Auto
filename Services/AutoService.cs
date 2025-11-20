using Tec_Web_Entidad.Models;
using Tec_Web_Entidad.Models.DTOS;
using Tec_Web_Entidad.Repositories;

namespace Tec_Web_Entidad.Services
{
    public class AutoService : IAutoService
    {
        private readonly IAutoRepository _repo;
        public AutoService(IAutoRepository repo) { _repo = repo; }

        public async Task<Auto> CreateAuto(CreateAutoDto dto)
        {
            var auto = new Auto
            {
                Id = Guid.NewGuid(),
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                Price = dto.Price
            };
            await _repo.Add(auto);
            return auto;
        }

        public async Task<IEnumerable<Auto>> GetAll() => await _repo.GetAll();

        public async Task<Auto> GetOne(Guid id) => await _repo.GetOne(id);

        public async Task<Auto> UpdateAuto(UpdateAutoDto dto, Guid id)
        {
            Auto? auto = await GetOne(id);
            if (auto == null) throw new Exception("Auto doesnt exist.");

            auto.Brand = dto.Brand;
            auto.Model = dto.Model;
            auto.Year = dto.Year;
            auto.Price = dto.Price;

            await _repo.Update(auto);
            return auto;
        }

        public async Task DeleteAuto(Guid id)
        {
            Auto? auto = (await GetAll()).FirstOrDefault(a => a.Id == id);
            if (auto == null) return;
            await _repo.Delete(auto);
        }
    }
}