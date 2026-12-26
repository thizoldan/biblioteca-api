using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Dapper;

namespace Biblioteca.Infrastructure
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDbConnectionFactory _factory;
        public UsuarioRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task AdicionarAsync(Usuario usuario)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "INSERT INTO usuarios (id, nome) VALUES (@Id, @Nome)";
            await connection.ExecuteAsync(sql, usuario);
        }

        public async Task<Usuario?> ObterPorIdAsync(Guid id)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "SELECT id AS Id, nome AS Nome FROM usuarios WHERE id = @Id";
            var registro = await connection.QuerySingleOrDefaultAsync<UsuarioRegistro>(sql, new { Id = id });
            return registro is null ? null : Usuario.Reconstituir(registro.Id, registro.Nome);
        }

        private sealed record UsuarioRegistro(Guid Id, string Nome);
    }
}
