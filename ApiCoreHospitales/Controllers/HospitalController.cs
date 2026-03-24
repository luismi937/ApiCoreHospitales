using ApiCoreHospitales.Model;
using ApiCoreHospitales.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiCoreHospitales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HospitalController : ControllerBase
    {
        private readonly RepositoryHospitales repo;

        public HospitalController(RepositoryHospitales repo)
        {
            this.repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<List<Hospital>>> GetHospitales()
        {
            return await this.repo.GetHospitalesAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hospital>> GetHospital(int id)
        {
            return await this.repo.GetHospitalAsync(id);

        }
    }
}
