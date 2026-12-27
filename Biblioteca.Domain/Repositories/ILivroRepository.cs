using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories
{
    public interface ILivroRepository
    {
        Task AdicionarAsync(Livro livro);
        Task<Livro?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Livro>> ListarAsync();
        Task AtualizarAsync(Livro livro);
    }
}
