namespace ParcelaFacil.Api.DTOs;

// Formato de saída de um curso (GET /api/cursos).
public record CursoDto(
    int Id,
    string Nome,
    string Descricao,
    string ImagemUrl,
    int PrecoCentavos);
