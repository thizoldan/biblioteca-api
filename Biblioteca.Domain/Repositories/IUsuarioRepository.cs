using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task AdicionarAsync(Usuario usuario);
        Task<Usuario?> ObterPorIdAsync(Guid id);
    }
}
