namespace ParcelaFacil.Api.DTOs;

// Resposta do GET /api/dashboard?periodo=...
// Somas em centavos como long: a soma de muitos valores int poderia passar do limite do int.
public record DashboardDto(
    string Periodo,
    DateTime InicioPeriodo,         // de quando o período começa (UTC) até agora

    // Filtrados pelo período:
    long TotalVendidoCentavos,      // soma das compras feitas no período
    long RecebidoCentavos,          // soma das parcelas pagas no período
    int QuantidadeCompras,
    int NovosAlunos,

    // Saldo atual (não mudam com o filtro):
    long AReceberCentavos,          // pendentes ainda no prazo
    long AtrasadoCentavos,          // pendentes com vencimento antes de hoje

    List<GraficoMesDto> Grafico);   // 12 meses: 5 anteriores, o atual e 6 seguintes
