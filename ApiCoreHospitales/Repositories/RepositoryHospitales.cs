using ApiCoreHospitales.Data;
using ApiCoreHospitales.Model;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreHospitales.Repositories
{
    public class RepositoryHospitales
    {
        private readonly HospitalContext context;

        public RepositoryHospitales(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Hospital>> GetHospitalesAsync()
        {
            return await this.context.Hospitales.ToListAsync();
        }

        public async Task<Hospital> GetHospitalAsync(int id)
        {
            return await this.context.Hospitales.FirstOrDefaultAsync(x => x.HospitalCod == id);
        }
    }
}
