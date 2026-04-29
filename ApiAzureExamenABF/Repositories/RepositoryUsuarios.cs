using ApiAzureExamenABF.Data;
using ApiAzureExamenABF.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiAzureExamenABF.Repositories
{
    public class RepositoryUsuarios : Controller
    {
        private CubosContext context;
        private BlobServiceClient client;
        public RepositoryUsuarios(CubosContext context, BlobServiceClient client)
        {
            this.context = context;
            this.client = client;
        }

        public async Task<UsuariosCubo> LoginAsync(string email, string password)
        {
            UsuariosCubo user = await this.context.Usuarios.FirstOrDefaultAsync(x => x.Email == email && x.Pass == password);
            if(user != null)
            {
                return user;
            }
            else
            {
                return null;
            }
        }

        public async Task RegisterAsync(UsuariosCubo user)
        {
            UsuariosCubo nuevoUsuario = new UsuariosCubo()
            {
                Id_usuario = user.Id_usuario,
                Nombre = user.Nombre,
                Email = user.Email,
                Pass = user.Pass,
                Imagen = user.Imagen
            };
            await this.context.Usuarios.AddAsync(nuevoUsuario);
            await this.context.SaveChangesAsync();
        }

        public async Task<Stream> GetBlobStreamAsync(string containerName, string blobName)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient(containerName);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            // 1. Comprobamos si la imagen existe para evitar excepciones 500
            if (!await blobClient.ExistsAsync())
            {
                return null;
            }

            // 2. Usamos Streaming para no colapsar la RAM de la API
            var response = await blobClient.DownloadStreamingAsync();

            return response.Value.Content;
        }


    }
}
