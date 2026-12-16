namespace ParcelaFacil.Api.DTOs;

// Corpo do POST /api/compras:
// { "cursoId": 1, "numeroParcelas": 10, "formaPagamento": "Pix",
//   "aluno": { "nome": "...", "cpf": "...", "email": "...", "telefone": "..." } }
public class CriarCompraDto
{
    public int CursoId { get; set; }
    public int NumeroParcelas { get; set; }

    // "Pix" ou "Boleto".
    public string? FormaPagamento { get; set; }

    public AlunoEntradaDto? Aluno { get; set; }
}
