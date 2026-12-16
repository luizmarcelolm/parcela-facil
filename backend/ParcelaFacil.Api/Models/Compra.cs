namespace ParcelaFacil.Api.Models;

// Tabela Compras.
public class Compra
{
    public int Id { get; set; }

    // Chave estrangeira para Alunos + propriedade de navegação.
    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;

    // Chave estrangeira para Cursos + propriedade de navegação.
    public int CursoId { get; set; }
    public Curso Curso { get; set; } = null!;

    // Copiado do preço do curso no momento da compra, em centavos.
    public int ValorTotalCentavos { get; set; }

    // De 1 a 12.
    public int NumeroParcelas { get; set; }

    public FormaPagamento FormaPagamento { get; set; }

    // Data da compra em UTC.
    public DateTime DataCompra { get; set; }

    // Parcelas geradas para esta compra.
    public List<Parcela> Parcelas { get; set; } = new();
}
