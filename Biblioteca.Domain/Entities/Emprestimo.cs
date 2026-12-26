namespace Biblioteca.Domain.Entities
{
    public class Emprestimo
    {
        public const int LimiteEmprestimosAtivos = 3;

        public Guid Id { get; private set; }
        public Guid LivroId { get; private set; }
        public Guid UsuarioId { get; private set; }
        public DateTime DataEmprestimo { get; private set; }
        public DateTime? DataDevolucao { get; private set; }

        public Emprestimo(Guid livroId, Guid usuarioId)
        {
            Id = Guid.NewGuid();
            LivroId = livroId;
            UsuarioId = usuarioId;
            DataEmprestimo = DateTime.UtcNow;
        }

        private Emprestimo()
        {
        }

        public void Devolver() => DataDevolucao = DateTime.UtcNow;
        public bool EstaAtivo => DataDevolucao is null;

        public static Emprestimo Reconstituir(Guid id, Guid livroId, Guid usuarioId, DateTime dataEmprestimo, DateTime? dataDevolucao) => new Emprestimo
        {
            Id = id,
            LivroId = livroId,
            UsuarioId = usuarioId,
            DataEmprestimo = dataEmprestimo,
            DataDevolucao = dataDevolucao
        };
    }
}
