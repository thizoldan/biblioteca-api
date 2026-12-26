using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Dapper;

namespace Biblioteca.Infrastructure
{
    public class EmprestimoRepository : IEmprestimoRepository
    {
        private readonly IDbConnectionFactory _factory;
        public EmprestimoRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task<int> ContarAtivosPorUsuarioAsync(Guid usuarioId)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "SELECT COUNT(*) FROM emprestimos WHERE usuario_id = @UsuarioId AND data_devolucao IS NULL";
            return await connection.ExecuteScalarAsync<int>(sql, new { UsuarioId = usuarioId });
        }

        public async Task AdicionarAsync(Emprestimo emprestimo)
        {
            using var connection = _factory.CreateConnection();
            const string sql = @"INSERT INTO emprestimos (id, livro_id, usuario_id, data_emprestimo)
                                  VALUES (@Id, @LivroId, @UsuarioId, @DataEmprestimo)";
            await connection.ExecuteAsync(sql, emprestimo);
        }

        public async Task<Emprestimo?> ObterPorIdAsync(Guid id)
        {
            using var connection = _factory.CreateConnection();
            const string sql = @"SELECT id AS Id, livro_id AS LivroId, usuario_id AS UsuarioId,
                                         data_emprestimo AS DataEmprestimo, data_devolucao AS DataDevolucao
                                  FROM emprestimos WHERE id = @Id";
            var registro = await connection.QuerySingleOrDefaultAsync<EmprestimoRegistro>(sql, new { Id = id });
            return registro is null
                ? null
                : Emprestimo.Reconstituir(registro.Id, registro.LivroId, registro.UsuarioId, registro.DataEmprestimo, registro.DataDevolucao);
        }

        public async Task AtualizarAsync(Emprestimo emprestimo)
        {
            using var connection = _factory.CreateConnection();
            const string sql = "UPDATE emprestimos SET data_devolucao = @DataDevolucao WHERE id = @Id";
            await connection.ExecuteAsync(sql, emprestimo);
        }

        private sealed record EmprestimoRegistro(Guid Id, Guid LivroId, Guid UsuarioId, DateTime DataEmprestimo, DateTime? DataDevolucao);
    }
}
