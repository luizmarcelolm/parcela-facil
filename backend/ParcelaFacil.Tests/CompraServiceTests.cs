using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Tests;

public class CompraServiceTests
{
    private static readonly DateTime DataCompra = new(2026, 3, 10, 13, 0, 0, DateTimeKind.Utc);

    // ---------- Regra de gerar parcelas (não usa banco) ----------

    [Theory]
    [InlineData(100000, 10)] // divisão exata: 10x de 10000
    [InlineData(89700, 7)]   // com sobra: 89700 / 7 = 12814, sobra 2
    [InlineData(199000, 12)]
    [InlineData(34900, 1)]   // à vista
    public void SomaDasParcelas_EhIgualAoTotal(int total, int numeroParcelas)
    {
        var parcelas = CompraService.GerarParcelas(total, numeroParcelas, DataCompra);

        Assert.Equal(numeroParcelas, parcelas.Count);
        Assert.Equal(total, parcelas.Sum(p => p.ValorCentavos));
    }

    [Fact]
    public void SobraDaDivisao_VaiParaAPrimeiraParcela()
    {
        // 1000 / 3 = 333, sobra 1 → 334 + 333 + 333
        var parcelas = CompraService.GerarParcelas(1000, 3, DataCompra);

        Assert.Equal(334, parcelas[0].ValorCentavos);
        Assert.Equal(333, parcelas[1].ValorCentavos);
        Assert.Equal(333, parcelas[2].ValorCentavos);
    }

    [Fact]
    public void Vencimentos_SaoMesAMesAPartirDaDataDaCompra()
    {
        // Compra em 10/03/2026 → 10/04, 10/05, 10/06
        var parcelas = CompraService.GerarParcelas(30000, 3, DataCompra);

        Assert.Equal(new DateOnly(2026, 4, 10), parcelas[0].Vencimento);
        Assert.Equal(new DateOnly(2026, 5, 10), parcelas[1].Vencimento);
        Assert.Equal(new DateOnly(2026, 6, 10), parcelas[2].Vencimento);
        Assert.All(parcelas, p => Assert.Equal(StatusParcela.Pendente, p.Status));
    }

    [Fact]
    public void TrezeParcelas_DaErro()
    {
        var erro = Assert.Throws<RegraDeNegocioException>(
            () => CompraService.GerarParcelas(100000, 13, DataCompra));

        Assert.Equal("O número de parcelas deve ser entre 1 e 12.", erro.Message);
    }

    // ---------- Criar compra (usa banco em memória) ----------

    [Fact]
    public async Task CpfExistente_ReutilizaOAluno()
    {
        // Banco em memória novo só para este teste.
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new AppDbContext(opcoes);

        var curso = new Curso { Nome = "Curso Teste", Descricao = "", ImagemUrl = "", PrecoCentavos = 50000 };
        var alunoExistente = new Aluno
        {
            Nome = "Ana Souza",
            Cpf = "12345678900",
            Email = "ana@email.com",
            Telefone = "12999990000",
            CriadoEm = DataCompra
        };
        db.Cursos.Add(curso);
        db.Alunos.Add(alunoExistente);
        db.SaveChanges();

        var service = new CompraService(
            new CursoRepository(db),
            new AlunoRepository(db),
            new CompraRepository(db));

        // Mesmo CPF, mesmo que com outro nome digitado.
        var compra = await service.CriarAsync(new CriarCompraDto
        {
            CursoId = curso.Id,
            NumeroParcelas = 5,
            FormaPagamento = "Pix",
            Aluno = new AlunoEntradaDto
            {
                Nome = "Ana S.",
                Cpf = "12345678900",
                Email = "outro@email.com",
                Telefone = "11911112222"
            }
        });

        Assert.Equal(1, db.Alunos.Count());                      // nenhum aluno novo
        var compraSalva = db.Compras.Single(c => c.Id == compra.Id);
        Assert.Equal(alunoExistente.Id, compraSalva.AlunoId);     // compra ligada ao aluno existente
        Assert.Equal(5, db.Parcelas.Count(p => p.CompraId == compra.Id));
    }
}
