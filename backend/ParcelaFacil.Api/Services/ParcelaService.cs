using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;

namespace ParcelaFacil.Api.Services;

// Regras ligadas a parcelas.
public class ParcelaService
{
    private readonly ParcelaRepository _parcelaRepository;

    public ParcelaService(ParcelaRepository parcelaRepository)
    {
        _parcelaRepository = parcelaRepository;
    }

    // Marca a parcela como paga e grava a data do pagamento.
    // Retorna null se a parcela não existe (o controller transforma em 404).
    // Parcela já paga → RegraDeNegocioException (400).
    public async Task<ParcelaDto?> PagarAsync(int id)
    {
        var parcela = await _parcelaRepository.BuscarPorIdAsync(id);
        if (parcela == null)
        {
            return null;
        }

        if (parcela.Status == StatusParcela.Paga)
        {
            throw new RegraDeNegocioException("Esta parcela já está paga.");
        }

        var agora = DateTime.UtcNow;
        parcela.Status = StatusParcela.Paga;
        parcela.DataPagamento = agora;
        await _parcelaRepository.SalvarAsync();

        return new ParcelaDto(
            parcela.Id,
            parcela.Numero,
            parcela.ValorCentavos,
            parcela.Vencimento,
            AlunoService.CalcularStatus(parcela, DateOnly.FromDateTime(agora)),
            parcela.DataPagamento);
    }
}
