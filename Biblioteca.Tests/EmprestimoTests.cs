using Biblioteca.Domain.Entities;

namespace Biblioteca.Tests;

public class EmprestimoTests
{
    [Fact]
    public void Devolver_DeveMarcarDataDevolucao()
    {
        var emprestimo = new Emprestimo(Guid.NewGuid(), Guid.NewGuid());
        emprestimo.Devolver();
        Assert.False(emprestimo.EstaAtivo);
    }
}
