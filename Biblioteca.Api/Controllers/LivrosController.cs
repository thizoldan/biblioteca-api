using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    public record CriarLivroRequest(string Titulo);

    [ApiController]
    [Route("livros")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livros;
        public LivrosController(ILivroRepository livros) => _livros = livros;

        [HttpPost]
        public async Task<IActionResult> Criar(CriarLivroRequest request)
        {
            var livro = new Livro(request.Titulo);
            await _livros.AdicionarAsync(livro);
            return CreatedAtAction(nameof(Criar), new { id = livro.Id }, livro);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var livros = await _livros.ListarAsync();
            return Ok(livros);
        }
    }
}
