using System.ComponentModel.DataAnnotations;
using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;

namespace ParcelaFacil.Api.Services;

// Regras de compra: gerar parcelas, simular e criar compra.
public class CompraService
{
    public const int MinimoParcelas = 1;
    public const int MaximoParcelas = 12;

    private readonly CursoRepository _cursoRepository;
    private readonly AlunoRepository _alunoRepository;
    private readonly CompraRepository _compraRepository;

    public CompraService(
        CursoRepository cursoRepository,
        AlunoRepository alunoRepository,
        CompraRepository compraRepository)
    {
        _cursoRepository = cursoRepository;
        _alunoRepository = alunoRepository;
        _compraRepository = compraRepository;
    }

    // Regra de negócio central do projeto:
    // - valor de cada parcela = total / número de parcelas (divisão inteira);
    // - a sobra da divisão vai para a 1ª parcela (a soma fica exatamente igual ao total);
    // - vencimento da parcela n = data da compra + n meses;
    // - todas começam Pendente.
    public static List<Parcela> GerarParcelas(int valorTotalCentavos, int numeroParcelas, DateTime dataCompra)
    {
        ValidarNumeroParcelas(numeroParcelas);

        var valorBase = valorTotalCentavos / numeroParcelas;
        var sobra = valorTotalCentavos % numeroParcelas;
        var dataBase = DateOnly.FromDateTime(dataCompra);

        var parcelas = new List<Parcela>();
        for (var numero = 1; numero <= numeroParcelas; numero++)
        {
            parcelas.Add(new Parcela
            {
                Numero = numero,
                ValorCentavos = numero == 1 ? valorBase + sobra : valorBase,
                Vencimento = dataBase.AddMonths(numero),
                Status = StatusParcela.Pendente
            });
        }

        return parcelas;
    }

    // GET /api/compras/simulacao: calcula as parcelas a partir de hoje, sem salvar.
    public async Task<SimulacaoDto> SimularAsync(int cursoId, int numeroParcelas)
    {
        ValidarNumeroParcelas(numeroParcelas);
        var curso = await BuscarCursoAsync(cursoId);

        var parcelas = GerarParcelas(curso.PrecoCentavos, numeroParcelas, DateTime.UtcNow);

        return new SimulacaoDto(
            curso.Id,
            curso.Nome,
            curso.PrecoCentavos,
            numeroParcelas,
            parcelas
                .Select(p => new ParcelaSimuladaDto(p.Numero, p.ValorCentavos, p.Vencimento))
                .ToList());
    }

    // POST /api/compras: valida, acha ou cria o aluno, cria a compra e as parcelas.
    public async Task<CompraDto> CriarAsync(CriarCompraDto dados)
    {
        // 1. Validações (qualquer problema → RegraDeNegocioException → 400).
        ValidarNumeroParcelas(dados.NumeroParcelas);
        var formaPagamento = ConverterFormaPagamento(dados.FormaPagamento);
        var alunoDados = ValidarAluno(dados.Aluno);
        var curso = await BuscarCursoAsync(dados.CursoId);

        // 2. Aluno: se o CPF já existe, usa o aluno existente; senão, cria um novo.
        var dataCompra = DateTime.UtcNow;
        var aluno = await _alunoRepository.BuscarPorCpfAsync(alunoDados.Cpf!);
        if (aluno == null)
        {
            aluno = new Aluno
            {
                Nome = alunoDados.Nome!.Trim(),
                Cpf = alunoDados.Cpf!,
                Email = alunoDados.Email!.Trim(),
                Telefone = alunoDados.Telefone!.Trim(),
                CriadoEm = dataCompra
            };
        }

        // 3. Compra com o preço copiado do curso e as parcelas geradas.
        var compra = new Compra
        {
            Aluno = aluno,
            Curso = curso,
            ValorTotalCentavos = curso.PrecoCentavos,
            NumeroParcelas = dados.NumeroParcelas,
            FormaPagamento = formaPagamento,
            DataCompra = dataCompra,
            Parcelas = GerarParcelas(curso.PrecoCentavos, dados.NumeroParcelas, dataCompra)
        };

        // 4. Salva tudo de uma vez (aluno novo, se houver, + compra + parcelas).
        await _compraRepository.AdicionarAsync(compra);

        return AlunoService.CompraParaDto(compra, DateOnly.FromDateTime(dataCompra));
    }

    private static void ValidarNumeroParcelas(int numeroParcelas)
    {
        if (numeroParcelas < MinimoParcelas || numeroParcelas > MaximoParcelas)
        {
            throw new RegraDeNegocioException(
                $"O número de parcelas deve ser entre {MinimoParcelas} e {MaximoParcelas}.");
        }
    }

    private async Task<Curso> BuscarCursoAsync(int cursoId)
    {
        var curso = await _cursoRepository.BuscarPorIdAsync(cursoId);
        if (curso == null)
        {
            throw new RegraDeNegocioException("Curso não encontrado.");
        }

        return curso;
    }

    // Só Pix ou Boleto (cartão de crédito não existe neste sistema).
    private static FormaPagamento ConverterFormaPagamento(string? formaPagamento)
    {
        if (formaPagamento == "Pix")
        {
            return FormaPagamento.Pix;
        }

        if (formaPagamento == "Boleto")
        {
            return FormaPagamento.Boleto;
        }

        throw new RegraDeNegocioException("A forma de pagamento deve ser Pix ou Boleto.");
    }

    private static AlunoEntradaDto ValidarAluno(AlunoEntradaDto? aluno)
    {
        if (aluno == null)
        {
            throw new RegraDeNegocioException("Informe os dados do aluno.");
        }

        if (string.IsNullOrWhiteSpace(aluno.Nome))
        {
            throw new RegraDeNegocioException("Informe o nome do aluno.");
        }

        // CPF: exatamente 11 números, sem pontos ou traço.
        if (aluno.Cpf == null || aluno.Cpf.Length != 11 || !aluno.Cpf.All(char.IsAsciiDigit))
        {
            throw new RegraDeNegocioException("O CPF deve ter 11 números, sem pontos ou traço.");
        }

        if (string.IsNullOrWhiteSpace(aluno.Email) || !new EmailAddressAttribute().IsValid(aluno.Email.Trim()))
        {
            throw new RegraDeNegocioException("Informe um e-mail válido.");
        }

        if (string.IsNullOrWhiteSpace(aluno.Telefone))
        {
            throw new RegraDeNegocioException("Informe o telefone do aluno.");
        }

        return aluno;
    }
}
