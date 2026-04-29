using ApiAzureExamenABF.Helpers;
using ApiAzureExamenABF.Models;
using ApiAzureExamenABF.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiAzureExamenABF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : Controller
    {
        private RepositoryPedidos repo;
        private HelperActionOAuthService helper;
        public PedidosController(RepositoryPedidos repo, HelperActionOAuthService helper)
        {
            this.repo = repo;
            this.helper = helper;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<CompraCubos>>> GetPedidos()
        {
                return await this.repo.GetPedidosAsync();
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> InsertPedido(CompraCubos cubos)
        {
                await this.repo.InsertPedidoAsync(cubos);
            return Ok();
        }
    }
}
