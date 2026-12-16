using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Tests;

// "Atrasada" não é salva no banco: é Pendente com vencimento antes de hoje.
public class CalculoAtrasadaTests
{
    private static readonly DateOnly Hoje = new(2026, 3, 18);

    [Theory]
    [InlineData(StatusParcela.Pendente, "2026-03-17", "Atrasada")] // venceu ontem e não foi paga
    [InlineData(StatusParcela.Pendente, "2026-01-10", "Atrasada")] // venceu há meses
    [InlineData(StatusParcela.Pendente, "2026-03-18", "Pendente")] // vence hoje: ainda no prazo
    [InlineData(StatusParcela.Pendente, "2026-04-18", "Pendente")] // vence no futuro
    [InlineData(StatusParcela.Paga, "2026-01-10", "Paga")]         // vencida, mas paga
    [InlineData(StatusParcela.Paga, "2026-04-18", "Paga")]         // paga antes de vencer
    public void CalcularStatus(StatusParcela statusNoBanco, string vencimento, string esperado)
    {
        var parcela = new Parcela
        {
            Status = statusNoBanco,
            Vencimento = DateOnly.Parse(vencimento)
        };

        Assert.Equal(esperado, AlunoService.CalcularStatus(parcela, Hoje));
    }
}
