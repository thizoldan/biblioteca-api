using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    public record CriarUsuarioRequest(string Nome);

    [ApiController]
    [Route("usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;
        public UsuariosController(IUsuarioRepository usuarios) => _usuarios = usuarios;

        [HttpPost]
        public async Task<IActionResult> Criar(CriarUsuarioRequest request)
        {
            var usuario = new Usuario(request.Nome);
            await _usuarios.AdicionarAsync(usuario);
            return CreatedAtAction(nameof(Criar), new { id = usuario.Id }, usuario);
        }
    }
}
