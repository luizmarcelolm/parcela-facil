namespace ParcelaFacil.Api.DTOs;

// Uma parcela da simulação (ainda não salva, por isso não tem Id nem status).
public record ParcelaSimuladaDto(
    int Numero,
    int ValorCentavos,
    DateOnly Vencimento);
