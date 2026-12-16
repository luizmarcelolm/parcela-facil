namespace ParcelaFacil.Api.DTOs;

// Formato de saída de um aluno (GET /api/alunos).
public record AlunoDto(
    int Id,
    string Nome,
    string Cpf,
    string Email,
    string Telefone,
    DateTime CriadoEm);
