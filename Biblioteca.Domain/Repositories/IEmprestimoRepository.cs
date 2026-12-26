using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories
{
    public interface IEmprestimoRepository
    {
        Task<int> ContarAtivosPorUsuarioAsync(Guid usuarioId);
        Task AdicionarAsync(Emprestimo emprestimo);
        Task<Emprestimo?> ObterPorIdAsync(Guid id);
        Task AtualizarAsync(Emprestimo emprestimo);
    }
}
