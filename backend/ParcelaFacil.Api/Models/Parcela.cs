namespace ParcelaFacil.Api.Models;

// Tabela Parcelas.
public class Parcela
{
    public int Id { get; set; }

    // Chave estrangeira para Compras + propriedade de navegação.
    public int CompraId { get; set; }
    public Compra Compra { get; set; } = null!;

    // 1, 2, 3...
    public int Numero { get; set; }

    // Valor em centavos.
    public int ValorCentavos { get; set; }

    // Só a data, sem hora.
    public DateOnly Vencimento { get; set; }

    public StatusParcela Status { get; set; }

    // Preenchida (em UTC) quando a parcela é paga. Nula enquanto pendente.
    public DateTime? DataPagamento { get; set; }
}
