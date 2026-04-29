using ApiAzureExamenABF.Data;
using ApiAzureExamenABF.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAzureExamenABF.Repositories
{
    public class RepositoryPedidos
    {
        private CubosContext context;
        public RepositoryPedidos(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<CompraCubos>> GetPedidosAsync()
        {
            return await this.context.Pedidos.ToListAsync();
        }

        public async Task InsertPedidoAsync(CompraCubos pedido)
        {
            pedido.Fechapedido = DateTime.Now;

            await this.context.AddAsync(pedido);
            await this.context.SaveChangesAsync();
        }
    }
}
