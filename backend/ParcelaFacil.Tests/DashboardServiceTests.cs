using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;
using ParcelaFacil.Api.Repositories;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Tests;

public class DashboardServiceTests
{
    // "Agora" fixo: quarta-feira, 18/03/2026, 15h UTC.
    // Semana começa na segunda 16/03; mês em 01/03; ano em 01/01.
    private static readonly DateTime Agora = new(2026, 3, 18, 15, 0, 0, DateTimeKind.Utc);

    private static DateTime Utc(int ano, int mes, int dia, int hora = 12) =>
        new(ano, mes, dia, hora, 0, 0, DateTimeKind.Utc);

    private static Parcela NovaParcela(int numero, int valor, DateOnly vencimento, DateTime? pagaEm = null)
    {
        return new Parcela
        {
            Numero = numero,
            ValorCentavos = valor,
            Vencimento = vencimento,
            Status = pagaEm == null ? StatusParcela.Pendente : StatusParcela.Paga,
            DataPagamento = pagaEm
        };
    }

    // Cenário (valores em centavos):
    //  Compra 1 — aluno Bruno (cadastrado 10/01), 10/01, total 30000, 3x de 10000:
    //    p1 vence 10/02, paga em 10/02 | p2 vence 10/03, PENDENTE (atrasada) | p3 vence 10/04, pendente
    //  Compra 2 — aluna Ana (cadastrada 17/03), 17/03, total 20000, 2x de 10000:
    //    p1 vence 17/04, paga HOJE (18/03) | p2 vence 17/05, pendente
    private static DashboardService CriarServiceComCenario(out AppDbContext db)
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        db = new AppDbContext(opcoes);

        var curso = new Curso { Nome = "Curso", Descricao = "", ImagemUrl = "", PrecoCentavos = 30000 };
        var bruno = new Aluno { Nome = "Bruno", Cpf = "23456789011", Email = "bruno@email.com", Telefone = "11988880002", CriadoEm = Utc(2026, 1, 10) };
        var ana = new Aluno { Nome = "Ana", Cpf = "12345678900", Email = "ana@email.com", Telefone = "12999990001", CriadoEm = Utc(2026, 3, 17) };

        db.Compras.Add(new Compra
        {
            Aluno = bruno, Curso = curso, ValorTotalCentavos = 30000, NumeroParcelas = 3,
            FormaPagamento = FormaPagamento.Boleto, DataCompra = Utc(2026, 1, 10),
            Parcelas =
            {
                NovaParcela(1, 10000, new DateOnly(2026, 2, 10), pagaEm: Utc(2026, 2, 10)),
                NovaParcela(2, 10000, new DateOnly(2026, 3, 10)),
                NovaParcela(3, 10000, new DateOnly(2026, 4, 10))
            }
        });
        db.Compras.Add(new Compra
        {
            Aluno = ana, Curso = curso, ValorTotalCentavos = 20000, NumeroParcelas = 2,
            FormaPagamento = FormaPagamento.Pix, DataCompra = Utc(2026, 3, 17),
            Parcelas =
            {
                NovaParcela(1, 10000, new DateOnly(2026, 4, 17), pagaEm: Utc(2026, 3, 18, 10)),
                NovaParcela(2, 10000, new DateOnly(2026, 5, 17))
            }
        });
        db.SaveChanges();

        return new DashboardService(new CompraRepository(db), new AlunoRepository(db), new ParcelaRepository(db));
    }

    [Theory]
    //          periodo   vendido compras novos recebido
    [InlineData("dia",          0, 0, 0, 10000)] // só o pagamento de hoje
    [InlineData("semana",   20000, 1, 1, 10000)] // compra da Ana (17/03)
    [InlineData("mes",      20000, 1, 1, 10000)]
    [InlineData("ano",      50000, 2, 2, 20000)] // as duas compras e os dois pagamentos
    public async Task TotaisDoDashboard_FiltradosPeloPeriodo(
        string periodo, long totalVendido, int quantidadeCompras, int novosAlunos, long recebido)
    {
        var service = CriarServiceComCenario(out var db);
        using (db)
        {
            var dashboard = await service.ObterAsync(periodo, Agora);

            Assert.Equal(totalVendido, dashboard.TotalVendidoCentavos);
            Assert.Equal(quantidadeCompras, dashboard.QuantidadeCompras);
            Assert.Equal(novosAlunos, dashboard.NovosAlunos);
            Assert.Equal(recebido, dashboard.RecebidoCentavos);
        }
    }

    [Theory]
    [InlineData("dia")]
    [InlineData("ano")]
    public async Task AReceberEAtrasado_SaoSaldoAtualEmQualquerPeriodo(string periodo)
    {
        var service = CriarServiceComCenario(out var db);
        using (db)
        {
            var dashboard = await service.ObterAsync(periodo, Agora);

            Assert.Equal(10000, dashboard.AtrasadoCentavos);  // compra 1, parcela 2 (venceu 10/03)
            Assert.Equal(20000, dashboard.AReceberCentavos);  // compra 1 p3 + compra 2 p2
        }
    }

    [Fact]
    public async Task Grafico_Tem12MesesSomandoPeloVencimento()
    {
        var service = CriarServiceComCenario(out var db);
        using (db)
        {
            var grafico = (await service.ObterAsync("mes", Agora)).Grafico;

            Assert.Equal(12, grafico.Count);
            Assert.Equal("2025-10", grafico.First().Mes); // 5 meses antes de março
            Assert.Equal("2026-09", grafico.Last().Mes);  // 6 meses depois de março

            var fevereiro = grafico.Single(g => g.Mes == "2026-02");
            Assert.Equal(10000, fevereiro.RecebidoCentavos);
            Assert.Equal(0, fevereiro.AReceberCentavos);

            var marco = grafico.Single(g => g.Mes == "2026-03");
            Assert.Equal(0, marco.RecebidoCentavos);
            Assert.Equal(10000, marco.AReceberCentavos); // a atrasada conta como a receber

            var abril = grafico.Single(g => g.Mes == "2026-04");
            Assert.Equal(10000, abril.RecebidoCentavos);  // paga adiantado, conta no mês do vencimento
            Assert.Equal(10000, abril.AReceberCentavos);

            var maio = grafico.Single(g => g.Mes == "2026-05");
            Assert.Equal(0, maio.RecebidoCentavos);
            Assert.Equal(10000, maio.AReceberCentavos);
        }
    }

    [Theory]
    [InlineData("dia", "2026-03-18")]
    [InlineData("semana", "2026-03-16")] // quarta 18/03 → segunda 16/03
    [InlineData("mes", "2026-03-01")]
    [InlineData("ano", "2026-01-01")]
    public void InicioDoPeriodo_NoCalendario(string periodo, string esperado)
    {
        var inicio = DashboardService.InicioDoPeriodo(periodo, Agora);

        Assert.Equal(DateTime.Parse(esperado), inicio.Date);
    }

    [Fact]
    public void Semana_NoDomingo_ComecaNaSegundaAnterior()
    {
        var domingo = new DateTime(2026, 3, 22, 9, 0, 0, DateTimeKind.Utc);

        var inicio = DashboardService.InicioDoPeriodo("semana", domingo);

        Assert.Equal(new DateTime(2026, 3, 16), inicio.Date);
    }

    [Fact]
    public void PeriodoInvalido_DaErro()
    {
        var erro = Assert.Throws<RegraDeNegocioException>(() => DashboardService.InicioDoPeriodo("hora", Agora));

        Assert.Equal("O período deve ser dia, semana, mes ou ano.", erro.Message);
    }
}
