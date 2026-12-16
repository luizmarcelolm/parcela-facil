namespace ParcelaFacil.Api.DTOs;

// Uma barra do gráfico: um mês (ex.: "2026-12"), somando as parcelas pelo vencimento.
// Recebido = parcelas pagas; AReceber = parcelas pendentes (inclui as atrasadas).
public record GraficoMesDto(
    string Mes,
    long RecebidoCentavos,
    long AReceberCentavos);
