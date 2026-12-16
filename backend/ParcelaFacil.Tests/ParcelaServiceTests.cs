using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Tests;

public class ParcelaServiceTests
{
    // Banco em memória novo, com 1 compra de 2 parcelas pendentes.
    private static AppDbContext CriarBancoComParcelas()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(opcoes);

        var dataCompra = new DateTime(2026, 3, 10, 13, 0, 0, DateTimeKind.Utc);
        db.Compras.Add(new Compra
        {
            Aluno = new Aluno { Nome = "Ana", Cpf = "12345678900", Email = "ana@email.com", Telefone = "12999990000", CriadoEm = dataCompra },
            Curso = new Curso { Nome = "Curso", Descricao = "", ImagemUrl = "", PrecoCentavos = 20000 },
            ValorTotalCentavos = 20000,
            NumeroParcelas = 2,
            FormaPagamento = FormaPagamento.Pix,
            DataCompra = dataCompra,
            Parcelas = CompraService.GerarParcelas(20000, 2, dataCompra)
        });
        db.SaveChanges();

        return db;
    }

    [Fact]
    public async Task PagarParcela_MudaParaPagaEGravaADataDePagamento()
    {
        using var db = CriarBancoComParcelas();
        var service = new ParcelaService(new ParcelaRepository(db));
        var parcelaId = db.Parcelas.First(p => p.Numero == 1).Id;

        var resultado = await service.PagarAsync(parcelaId);

        Assert.NotNull(resultado);
        Assert.Equal("Paga", resultado.Status);
        Assert.NotNull(resultado.DataPagamento);

        // Conferindo o que ficou salvo no banco.
        var salva = db.Parcelas.Single(p => p.Id == parcelaId);
        Assert.Equal(StatusParcela.Paga, salva.Status);
        Assert.NotNull(salva.DataPagamento);

        // A outra parcela continua pendente.
        Assert.Equal(StatusParcela.Pendente, db.Parcelas.Single(p => p.Numero == 2).Status);
    }

    [Fact]
    public async Task PagarDuasVezes_DaErro()
    {
        using var db = CriarBancoComParcelas();
        var service = new ParcelaService(new ParcelaRepository(db));
        var parcelaId = db.Parcelas.First(p => p.Numero == 1).Id;

        await service.PagarAsync(parcelaId);
        var dataDoPrimeiroPagamento = db.Parcelas.Single(p => p.Id == parcelaId).DataPagamento;

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(() => service.PagarAsync(parcelaId));

        Assert.Equal("Esta parcela já está paga.", erro.Message);
        // A data do primeiro pagamento não foi alterada.
        Assert.Equal(dataDoPrimeiroPagamento, db.Parcelas.Single(p => p.Id == parcelaId).DataPagamento);
    }

    [Fact]
    public async Task PagarParcelaInexistente_RetornaNull()
    {
        using var db = CriarBancoComParcelas();
        var service = new ParcelaService(new ParcelaRepository(db));

        var resultado = await service.PagarAsync(99999);

        Assert.Null(resultado);
    }
}
