using System.Globalization;
using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;

namespace ParcelaFacil.Api.Services;

// Números do dashboard.
public class DashboardService
{
    private readonly CompraRepository _compraRepository;
    private readonly AlunoRepository _alunoRepository;
    private readonly ParcelaRepository _parcelaRepository;

    public DashboardService(
        CompraRepository compraRepository,
        AlunoRepository alunoRepository,
        ParcelaRepository parcelaRepository)
    {
        _compraRepository = compraRepository;
        _alunoRepository = alunoRepository;
        _parcelaRepository = parcelaRepository;
    }

    // "agora" vem de fora (o controller passa DateTime.UtcNow) para os testes
    // poderem usar uma data fixa.
    public async Task<DashboardDto> ObterAsync(string? periodo, DateTime agora)
    {
        var inicio = InicioDoPeriodo(periodo, agora);
        var fim = agora.Date.AddDays(1); // até o fim de hoje
        var hoje = DateOnly.FromDateTime(agora);

        // ---------- Cards filtrados pelo período ----------
        var compras = await _compraRepository.ListarNoPeriodoAsync(inicio, fim);
        var novosAlunos = await _alunoRepository.ContarCriadosNoPeriodoAsync(inicio, fim);
        var pagas = await _parcelaRepository.ListarPagasNoPeriodoAsync(inicio, fim);

        // ---------- Cards de saldo atual ----------
        var pendentes = await _parcelaRepository.ListarPendentesAsync();
        var atrasadas = pendentes.Where(p => AlunoService.CalcularStatus(p, hoje) == "Atrasada").ToList();
        var noPrazo = pendentes.Where(p => AlunoService.CalcularStatus(p, hoje) == "Pendente").ToList();

        // ---------- Gráfico: 5 meses antes, o atual e 6 depois ----------
        var primeiroMes = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(-5);
        var ultimoDia = primeiroMes.AddMonths(12).AddDays(-1);
        var parcelasDoGrafico = await _parcelaRepository.ListarPorVencimentoAsync(primeiroMes, ultimoDia);

        var grafico = new List<GraficoMesDto>();
        for (var i = 0; i < 12; i++)
        {
            var mes = primeiroMes.AddMonths(i);
            var doMes = parcelasDoGrafico
                .Where(p => p.Vencimento.Year == mes.Year && p.Vencimento.Month == mes.Month)
                .ToList();

            grafico.Add(new GraficoMesDto(
                mes.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                doMes.Where(p => p.Status == StatusParcela.Paga).Sum(p => (long)p.ValorCentavos),
                doMes.Where(p => p.Status == StatusParcela.Pendente).Sum(p => (long)p.ValorCentavos)));
        }

        return new DashboardDto(
            periodo!,
            inicio,
            compras.Sum(c => (long)c.ValorTotalCentavos),
            pagas.Sum(p => (long)p.ValorCentavos),
            compras.Count,
            novosAlunos,
            noPrazo.Sum(p => (long)p.ValorCentavos),
            atrasadas.Sum(p => (long)p.ValorCentavos),
            grafico);
    }

    // Início do período no calendário (UTC):
    // dia = hoje; semana = segunda-feira desta semana; mes = dia 1; ano = 1º de janeiro.
    public static DateTime InicioDoPeriodo(string? periodo, DateTime agora)
    {
        var hoje = agora.Date;

        switch (periodo)
        {
            case "dia":
                return hoje;
            case "semana":
                // DayOfWeek: domingo = 0, segunda = 1 ... sábado = 6.
                // Dias desde a última segunda: segunda → 0, terça → 1 ... domingo → 6.
                var diasDesdeSegunda = ((int)hoje.DayOfWeek + 6) % 7;
                return hoje.AddDays(-diasDesdeSegunda);
            case "mes":
                return new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            case "ano":
                return new DateTime(hoje.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            default:
                throw new RegraDeNegocioException("O período deve ser dia, semana, mes ou ano.");
        }
    }
}
