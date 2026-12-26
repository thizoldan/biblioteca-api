using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    public record CriarEmprestimoRequest(Guid LivroId, Guid UsuarioId);

    [ApiController]
    [Route("emprestimos")]
    public class EmprestimosController : ControllerBase
    {
        private readonly IEmprestimoRepository _emprestimos;
        private readonly ILivroRepository _livros;
        private readonly IUsuarioRepository _usuarios;

        public EmprestimosController(IEmprestimoRepository emprestimos, ILivroRepository livros, IUsuarioRepository usuarios)
        {
            _emprestimos = emprestimos;
            _livros = livros;
            _usuarios = usuarios;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CriarEmprestimoRequest request)
        {
            var usuario = await _usuarios.ObterPorIdAsync(request.UsuarioId)
                ?? throw new NaoEncontradoException("Usuário não encontrado.");

            var livro = await _livros.ObterPorIdAsync(request.LivroId)
                ?? throw new NaoEncontradoException("Livro não encontrado.");

            if (livro.Emprestado)
                throw new RegraDeNegocioException("Livro já está emprestado.");

            var ativos = await _emprestimos.ContarAtivosPorUsuarioAsync(request.UsuarioId);
            if (ativos >= Emprestimo.LimiteEmprestimosAtivos)
                throw new RegraDeNegocioException("Usuário já atingiu o limite de empréstimos ativos.");

            livro.MarcarComoEmprestado();
            await _livros.AtualizarAsync(livro);

            var emprestimo = new Emprestimo(request.LivroId, request.UsuarioId);
            await _emprestimos.AdicionarAsync(emprestimo);
            return CreatedAtAction(nameof(Criar), new { id = emprestimo.Id }, emprestimo);
        }

        [HttpPost("{id}/devolucao")]
        public async Task<IActionResult> Devolver(Guid id)
        {
            var emprestimo = await _emprestimos.ObterPorIdAsync(id)
                ?? throw new NaoEncontradoException("Empréstimo não encontrado.");

            emprestimo.Devolver();
            await _emprestimos.AtualizarAsync(emprestimo);

            var livro = await _livros.ObterPorIdAsync(emprestimo.LivroId)
                ?? throw new NaoEncontradoException("Livro não encontrado.");
            livro.MarcarComoDevolvido();
            await _livros.AtualizarAsync(livro);

            return NoContent();
        }
    }
}
