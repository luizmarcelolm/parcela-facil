namespace ParcelaFacil.Api.DTOs;

// Formato de saída de uma compra com suas parcelas (GET /api/alunos/{id}/compras).
// FormaPagamento vem como texto: "Pix" ou "Boleto".
public record CompraDto(
    int Id,
    int CursoId,
    string CursoNome,
    int ValorTotalCentavos,
    int NumeroParcelas,
    string FormaPagamento,
    DateTime DataCompra,
    List<ParcelaDto> Parcelas);
