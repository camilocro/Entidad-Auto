using Microsoft.EntityFrameworkCore;
using Tec_Web_Entidad.Data;
using Tec_Web_Entidad.Models;

namespace Tec_Web_Entidad.Repositories
{
    public class AutoRepository : IAutoRepository
    {
        private readonly AppDbContext _db;
        public AutoRepository(AppDbContext db) { _db = db; }

        public async Task Add(Auto auto)
        {
            await _db.Autos.AddAsync(auto);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Auto>> GetAll() => await _db.Autos.ToListAsync();

        public async Task<Auto?> GetOne(Guid id) => await _db.Autos.FirstOrDefaultAsync(x => x.Id == id);

        public async Task Update(Auto auto)
        {
            _db.Autos.Update(auto);
            await _db.SaveChangesAsync();
        }

        public async Task Delete(Auto auto)
        {
            _db.Autos.Remove(auto);
            await _db.SaveChangesAsync();
        }
    }
}