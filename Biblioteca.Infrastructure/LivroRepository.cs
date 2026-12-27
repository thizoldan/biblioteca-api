using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Dapper;

namespace Biblioteca.Infrastructure
{
    public class LivroRepository : ILivroRepository
    {
        private readonly IDbConnectionFactory _factory;
        public LivroRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task AdicionarAsync(Livro livro)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "INSERT INTO livros (id, titulo, emprestado) VALUES (@Id, @Titulo, @Emprestado)";
            await connection.ExecuteAsync(sql, livro);
        }

        public async Task<Livro?> ObterPorIdAsync(Guid id)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "SELECT id AS Id, titulo AS Titulo, emprestado AS Emprestado FROM livros WHERE id = @Id";
            var registro = await connection.QuerySingleOrDefaultAsync<LivroRegistro>(sql, new { Id = id });
            return registro is null ? null : Livro.Reconstituir(registro.Id, registro.Titulo, registro.Emprestado);
        }

        public async Task<IEnumerable<Livro>> ListarAsync()
        {
            using var connection = _factory.CreateConnection();
            const string sql = "SELECT id AS Id, titulo AS Titulo, emprestado AS Emprestado FROM livros";
            var registros = await connection.QueryAsync<LivroRegistro>(sql);
            return registros.Select(r => Livro.Reconstituir(r.Id, r.Titulo, r.Emprestado));
        }

        public async Task AtualizarAsync(Livro livro)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "UPDATE livros SET titulo = @Titulo, emprestado = @Emprestado WHERE id = @Id";
            await connection.ExecuteAsync(sql, livro);
        }

        private sealed record LivroRegistro(Guid Id, string Titulo, bool Emprestado);
    }
}
