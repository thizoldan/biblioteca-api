namespace Biblioteca.Domain.Entities
{
    public class Livro
    {
        public Guid Id { get; private set; }
        public string Titulo { get; private set; }
        public bool Emprestado { get; private set; }

        public Livro(string titulo)
        {
            Id = Guid.NewGuid();
            Titulo = titulo;
            Emprestado = false;
        }

        private Livro()
        {
            Titulo = string.Empty;
        }

        public void MarcarComoEmprestado()
        {
            if (Emprestado)
                throw new InvalidOperationException("Livro já está emprestado.");
            Emprestado = true;
        }

        public void MarcarComoDevolvido() => Emprestado = false;

        public static Livro Reconstituir(Guid id, string titulo, bool emprestado) => new Livro
        {
            Id = id,
            Titulo = titulo,
            Emprestado = emprestado
        };
    }
}
