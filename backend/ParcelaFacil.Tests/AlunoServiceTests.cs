using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Tests;

public class AlunoServiceTests
{
    // Banco em memória novo, com 2 alunos: Ana (1 compra de 3 parcelas) e Bruno (1 compra de 2 parcelas).
    private static AppDbContext CriarBancoComDoisAlunos()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(opcoes);

        var dataCompra = new DateTime(2026, 3, 10, 13, 0, 0, DateTimeKind.Utc);
        var curso = new Curso { Nome = "Curso", Descricao = "", ImagemUrl = "", PrecoCentavos = 30000 };

        db.Compras.Add(new Compra
        {
            Aluno = new Aluno { Nome = "Ana", Cpf = "12345678900", Email = "ana@email.com", Telefone = "12999990000", CriadoEm = dataCompra },
            Curso = curso,
            ValorTotalCentavos = 30000,
            NumeroParcelas = 3,
            FormaPagamento = FormaPagamento.Pix,
            DataCompra = dataCompra,
            Parcelas = CompraService.GerarParcelas(30000, 3, dataCompra)
        });
        db.Compras.Add(new Compra
        {
            Aluno = new Aluno { Nome = "Bruno", Cpf = "98765432100", Email = "bruno@email.com", Telefone = "12988880000", CriadoEm = dataCompra },
            Curso = curso,
            ValorTotalCentavos = 30000,
            NumeroParcelas = 2,
            FormaPagamento = FormaPagamento.Boleto,
            DataCompra = dataCompra,
            Parcelas = CompraService.GerarParcelas(30000, 2, dataCompra)
        });
        db.SaveChanges();

        return db;
    }

    private static AlunoService CriarService(AppDbContext db)
    {
        return new AlunoService(new AlunoRepository(db), new CompraRepository(db));
    }

    [Fact]
    public async Task Excluir_ApagaOAlunoComComprasEParcelas()
    {
        using var db = CriarBancoComDoisAlunos();
        var ana = db.Alunos.Single(a => a.Nome == "Ana");

        var excluiu = await CriarService(db).ExcluirAsync(ana.Id);

        Assert.True(excluiu);
        Assert.False(db.Alunos.Any(a => a.Nome == "Ana"));
        // Sobram só a compra e as 2 parcelas do Bruno.
        Assert.Equal(1, db.Compras.Count());
        Assert.Equal(2, db.Parcelas.Count());
        Assert.True(db.Alunos.Any(a => a.Nome == "Bruno"));
    }

    [Fact]
    public async Task ExcluirAlunoInexistente_RetornaFalse()
    {
        using var db = CriarBancoComDoisAlunos();

        var excluiu = await CriarService(db).ExcluirAsync(999);

        Assert.False(excluiu);
        Assert.Equal(2, db.Alunos.Count());
    }
}
