namespace ParcelaFacil.Api.DTOs;

// Formato de saída de uma parcela.
// Status vem como texto: "Paga", "Pendente" ou "Atrasada" (esta é calculada, não vem do banco).
public record ParcelaDto(
    int Id,
    int Numero,
    int ValorCentavos,
    DateOnly Vencimento,
    string Status,
    DateTime? DataPagamento);
