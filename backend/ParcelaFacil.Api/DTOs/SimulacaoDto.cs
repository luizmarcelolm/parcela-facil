namespace ParcelaFacil.Api.DTOs;

// Resposta do GET /api/compras/simulacao: como ficariam as parcelas, sem salvar nada.
public record SimulacaoDto(
    int CursoId,
    string CursoNome,
    int ValorTotalCentavos,
    int NumeroParcelas,
    List<ParcelaSimuladaDto> Parcelas);
