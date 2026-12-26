namespace Biblioteca.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }

        public Usuario(string nome)
        {
            Id = Guid.NewGuid();
            Nome = nome;
        }

        private Usuario()
        {
            Nome = string.Empty;
        }

        public static Usuario Reconstituir(Guid id, string nome) => new Usuario
        {
            Id = id,
            Nome = nome
        };
    }
}
