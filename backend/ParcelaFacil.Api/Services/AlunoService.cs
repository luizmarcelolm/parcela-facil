using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;

namespace ParcelaFacil.Api.Services;

// Regras ligadas a alunos e às compras deles.
public class AlunoService
{
    private readonly AlunoRepository _alunoRepository;
    private readonly CompraRepository _compraRepository;

    public AlunoService(AlunoRepository alunoRepository, CompraRepository compraRepository)
    {
        _alunoRepository = alunoRepository;
        _compraRepository = compraRepository;
    }

    // Lista os alunos, filtrando pela busca (nome, CPF, e-mail ou telefone).
    public async Task<List<AlunoDto>> ListarAsync(string? busca)
    {
        var alunos = await _alunoRepository.ListarAsync(busca);

        return alunos
            .Select(a => new AlunoDto(a.Id, a.Nome, a.Cpf, a.Email, a.Telefone, a.CriadoEm))
            .ToList();
    }

    // Compras do aluno com as parcelas.
    // Retorna null se o aluno não existe (o controller transforma em 404).
    public async Task<List<CompraDto>?> ListarComprasAsync(int alunoId)
    {
        if (!await _alunoRepository.ExisteAsync(alunoId))
        {
            return null;
        }

        var compras = await _compraRepository.ListarPorAlunoAsync(alunoId);
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);

        return compras
            .Select(c => CompraParaDto(c, hoje))
            .ToList();
    }

    // Apaga o aluno com as compras e parcelas dele.
    // Retorna false se o aluno não existe (o controller transforma em 404).
    public async Task<bool> ExcluirAsync(int alunoId)
    {
        return await _alunoRepository.ExcluirAsync(alunoId);
    }

    // Converte uma compra (com Curso e Parcelas carregados) para o formato de saída.
    // Também usado pelo CompraService para devolver a compra recém-criada.
    public static CompraDto CompraParaDto(Compra compra, DateOnly hoje)
    {
        return new CompraDto(
            compra.Id,
            compra.CursoId,
            compra.Curso.Nome,
            compra.ValorTotalCentavos,
            compra.NumeroParcelas,
            compra.FormaPagamento.ToString(),
            compra.DataCompra,
            compra.Parcelas
                .OrderBy(p => p.Numero)
                .Select(p => new ParcelaDto(
                    p.Id,
                    p.Numero,
                    p.ValorCentavos,
                    p.Vencimento,
                    CalcularStatus(p, hoje),
                    p.DataPagamento))
                .ToList());
    }

    // "Atrasada" não é salva no banco: é Pendente com vencimento antes de hoje.
    public static string CalcularStatus(Parcela parcela, DateOnly hoje)
    {
        if (parcela.Status == StatusParcela.Paga)
        {
            return "Paga";
        }

        if (parcela.Vencimento < hoje)
        {
            return "Atrasada";
        }

        return "Pendente";
    }
}
