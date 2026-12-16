namespace ParcelaFacil.Api.DTOs;

// Dados do aluno enviados no POST /api/compras.
// Os campos aceitam null para que a validação fique toda no CompraService,
// com mensagens no mesmo formato.
public class AlunoEntradaDto
{
    public string? Nome { get; set; }
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
}
