using ApiAzureExamenABF.Models;
using ApiAzureExamenABF.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiAzureExamenABF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        public CubosController(RepositoryCubos repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cubo>>> GetCubos()
        {
            return await this.repo.GetCubosAsync();
        }
        [HttpGet]
        [Route("getcubos/id")]
        public async Task<ActionResult<Cubo>> FindCubo(int id)
        {
            return await this.repo.FindCuboAsync(id);
        }
    }
}
