using ApiAzureExamenABF.Data;
using ApiAzureExamenABF.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAzureExamenABF.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        public RepositoryCubos(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            List<Cubo> cubos =await this.context.Cubos.ToListAsync();
            foreach(Cubo cubo in cubos)
            {
                string nombre = cubo.imagen;
                cubo.imagen = "https://storagetajamarabf.blob.core.windows.net/cubo/" + nombre;
            }
            return cubos;
        }

        public async Task<Cubo> FindCuboAsync(int id)
        {
            Cubo cubo = await this.context.Cubos.FirstOrDefaultAsync(x => x.Id_cubo == id);
            string nombre = cubo.imagen;
            cubo.imagen = "https://storagetajamarabf.blob.core.windows.net/cubo/" + nombre;
            return cubo;
        }
    }
}
