using ApiAzureExamenABF.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAzureExamenABF.Data
{
    public class CubosContext:DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> options) : base(options) { }
        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<CompraCubos> Pedidos{ get; set; }
        public DbSet<UsuariosCubo> Usuarios { get; set; }
    }
}
