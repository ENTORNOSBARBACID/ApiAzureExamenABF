using ApiAzureExamenABF.Helpers;
using ApiAzureExamenABF.Models;
using ApiAzureExamenABF.Repositories;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAzureExamenABF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private HelperActionOAuthService helper;
        private RepositoryUsuarios repo;
        private IWebHostEnvironment env;

        // 1. Añadimos el BlobServiceClient a nivel de clase
        private BlobServiceClient blobClient;

        // 2. Lo pedimos en el constructor
        public AuthController(RepositoryUsuarios repo, HelperActionOAuthService helper, IWebHostEnvironment env, BlobServiceClient blobClient)
        {
            this.repo = repo;
            this.helper = helper;
            this.env = env;
            this.blobClient = blobClient;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> Register(RegisterModel user)
        {
            if (user.fileImagen == null || string.IsNullOrEmpty(user.fileImagen.fileContent))
            {
                return BadRequest("El archivo está vacío o el JSON es incorrecto.");
            }

            string base64Data = user.fileImagen.fileContent;
            if (base64Data.Contains(","))
            {
                base64Data = base64Data.Split(',')[1];
            }
            byte[] imageBytes = Convert.FromBase64String(base64Data);

            string nombreArchivoFinal = user.fileImagen.fileName;
            string containerName = "usuario";

            try
            {
                // 3. Usamos el cliente inyectado directamente. ¡Ni URLs ni Secretos aquí!
                BlobContainerClient containerClient = this.blobClient.GetBlobContainerClient(containerName);

                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                BlobClient blob = containerClient.GetBlobClient(nombreArchivoFinal);

                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    await blob.UploadAsync(stream, overwrite: true);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al subir la imagen al Blob: {ex.Message}");
            }

            user.Usuario.Imagen = nombreArchivoFinal;

            await this.repo.RegisterAsync(user.Usuario);

            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginModel login)
        {
            UsuariosCubo user = await this.repo.LoginAsync(login.Email, login.Pass);
            if (user != null)
            {
                string jsonUsuario = JsonConvert.SerializeObject(user);
                string jsonCifrado = HelperCifrado.CifrarString(jsonUsuario);
                Claim[] claims = new[]
                {
                    new Claim("UserData", jsonCifrado)
                };

                SigningCredentials credentials = new SigningCredentials
                    (this.helper.GetKeyToken(), SecurityAlgorithms.HmacSha256);
                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: this.helper.Issuer,
                    audience: this.helper.Audience,
                    signingCredentials: credentials,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(20),
                    notBefore: DateTime.UtcNow
                );
                return Ok(new
                {
                    response = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpGet]
        [Authorize]
        [Route("[action]")]
        public async Task<UsuariosCubo> Perfil()
        {
            UsuariosCubo user = this.helper.GetUsuario();
            return user;
        }

        [HttpGet]
        [Route("[action]/{blobName}")]
        public async Task<IActionResult> VerImagen(string blobName)
        {
            Stream stream = await this.repo.GetBlobStreamAsync("usuario", blobName);

            if (stream == null)
            {
                return NotFound("La imagen no existe en el servidor.");
            }

            return File(stream, "image/jpeg");
        }
    }
}