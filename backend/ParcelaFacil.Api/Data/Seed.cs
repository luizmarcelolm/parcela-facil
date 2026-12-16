using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Data;

// Dados iniciais: 6 cursos, 8 alunos e 12 compras com parcelas pagas,
// pendentes e atrasadas, para o dashboard não abrir vazio.
// As datas são relativas ao dia em que o seed roda (ex.: "5 meses atrás").
public static class Seed
{
    public static void Executar(AppDbContext db)
    {
        // Só roda se a tabela de cursos estiver vazia.
        if (db.Cursos.Any())
        {
            return;
        }

        // ---------- Cursos (preços em centavos) ----------
        var marketing = new Curso
        {
            Nome = "Marketing Digital",
            Descricao = "Redes sociais, anúncios pagos e funil de vendas para atrair clientes pela internet.",
            ImagemUrl = "/cursos/marketing-digital.svg",
            PrecoCentavos = 89700 // R$ 897,00
        };
        var excel = new Curso
        {
            Nome = "Excel do Zero ao Avançado",
            Descricao = "Fórmulas, tabelas dinâmicas, gráficos e automação de planilhas do dia a dia.",
            ImagemUrl = "/cursos/excel.svg",
            PrecoCentavos = 39700 // R$ 397,00
        };
        var ingles = new Curso
        {
            Nome = "Inglês para Negócios",
            Descricao = "Conversação, e-mails e reuniões em inglês para o ambiente de trabalho.",
            ImagemUrl = "/cursos/ingles.svg",
            PrecoCentavos = 149700 // R$ 1.497,00
        };
        var fotografia = new Curso
        {
            Nome = "Fotografia com Celular",
            Descricao = "Luz, enquadramento e edição para fazer fotos profissionais só com o celular.",
            ImagemUrl = "/cursos/fotografia.svg",
            PrecoCentavos = 34900 // R$ 349,00
        };
        var programacao = new Curso
        {
            Nome = "Programação para Iniciantes",
            Descricao = "Lógica de programação e primeiros projetos, sem precisar de experiência anterior.",
            ImagemUrl = "/cursos/programacao.svg",
            PrecoCentavos = 199000 // R$ 1.990,00
        };
        var financas = new Curso
        {
            Nome = "Finanças Pessoais",
            Descricao = "Orçamento, controle de dívidas e primeiros investimentos.",
            ImagemUrl = "/cursos/financas.svg",
            PrecoCentavos = 49700 // R$ 497,00
        };

        // ---------- Alunos (dados fictícios; CPF e telefone só com números) ----------
        var ana = NovoAluno("Ana Souza", "12345678900", "ana.souza@email.com", "12999990001");
        var bruno = NovoAluno("Bruno Lima", "23456789011", "bruno.lima@email.com", "11988880002");
        var carla = NovoAluno("Carla Mendes", "34567890122", "carla.mendes@email.com", "21977770003");
        var diego = NovoAluno("Diego Ferreira", "45678901233", "diego.ferreira@email.com", "31966660004");
        var elisa = NovoAluno("Elisa Rocha", "56789012344", "elisa.rocha@email.com", "41955550005");
        var felipe = NovoAluno("Felipe Araújo", "67890123455", "felipe.araujo@email.com", "51944440006");
        var gabriela = NovoAluno("Gabriela Costa", "78901234566", "gabriela.costa@email.com", "61933330007");
        var henrique = NovoAluno("Henrique Alves", "89012345677", "henrique.alves@email.com", "71922220008");

        // ---------- Compras ----------
        // mesesAtras/diasAtras: quando a compra foi feita.
        // parcelasPagas: quantas das primeiras parcelas já foram pagas.
        // Parcela vencida e não paga = atrasada.
        var compras = new List<Compra>
        {
            NovaCompra(ana,      marketing,   10, FormaPagamento.Pix,    6, 5,  6), // em dia
            NovaCompra(bruno,    excel,        3, FormaPagamento.Boleto, 5, 10, 3), // quitada
            NovaCompra(carla,    ingles,      12, FormaPagamento.Pix,    5, 2,  3), // 2 atrasadas
            NovaCompra(diego,    programacao, 12, FormaPagamento.Boleto, 4, 8,  4), // em dia
            NovaCompra(elisa,    fotografia,   1, FormaPagamento.Pix,    4, 1,  1), // à vista, paga
            NovaCompra(felipe,   financas,     6, FormaPagamento.Boleto, 3, 12, 1), // 2 atrasadas
            NovaCompra(ana,      excel,        2, FormaPagamento.Pix,    3, 3,  2), // quitada
            NovaCompra(gabriela, marketing,    8, FormaPagamento.Pix,    2, 6,  2), // em dia
            NovaCompra(henrique, ingles,      10, FormaPagamento.Boleto, 2, 15, 0), // 2 atrasadas
            NovaCompra(bruno,    programacao,  6, FormaPagamento.Pix,    1, 4,  1), // em dia
            NovaCompra(gabriela, financas,     4, FormaPagamento.Boleto, 0, 20, 0), // nada vencido
            NovaCompra(diego,    fotografia,   3, FormaPagamento.Pix,    0, 2,  0)  // nada vencido
        };

        // O aluno foi "criado" no dia da sua primeira compra.
        var alunos = new List<Aluno> { ana, bruno, carla, diego, elisa, felipe, gabriela, henrique };
        foreach (var aluno in alunos)
        {
            aluno.CriadoEm = compras
                .Where(c => c.Aluno == aluno)
                .Min(c => c.DataCompra);
        }

        db.Cursos.AddRange(marketing, excel, ingles, fotografia, programacao, financas);
        db.Alunos.AddRange(alunos);
        db.Compras.AddRange(compras); // as parcelas vão junto, pela lista Compra.Parcelas
        db.SaveChanges();
    }

    private static Aluno NovoAluno(string nome, string cpf, string email, string telefone)
    {
        return new Aluno
        {
            Nome = nome,
            Cpf = cpf,
            Email = email,
            Telefone = telefone
        };
    }

    private static Compra NovaCompra(
        Aluno aluno,
        Curso curso,
        int numeroParcelas,
        FormaPagamento formaPagamento,
        int mesesAtras,
        int diasAtras,
        int parcelasPagas)
    {
        // Hoje às 13h (UTC), voltando os meses e dias indicados.
        var dataCompra = DateTime.UtcNow.Date
            .AddHours(13)
            .AddMonths(-mesesAtras)
            .AddDays(-diasAtras);

        var compra = new Compra
        {
            Aluno = aluno,
            Curso = curso,
            ValorTotalCentavos = curso.PrecoCentavos, // copiado do preço do curso
            NumeroParcelas = numeroParcelas,
            FormaPagamento = formaPagamento,
            DataCompra = dataCompra
        };

        // Regra de negócio: divisão inteira, sobra na 1ª parcela,
        // vencimento da parcela n = data da compra + n meses.
        var valorBase = compra.ValorTotalCentavos / numeroParcelas;
        var sobra = compra.ValorTotalCentavos % numeroParcelas;

        for (var numero = 1; numero <= numeroParcelas; numero++)
        {
            var parcela = new Parcela
            {
                Numero = numero,
                ValorCentavos = numero == 1 ? valorBase + sobra : valorBase,
                Vencimento = DateOnly.FromDateTime(dataCompra).AddMonths(numero),
                Status = StatusParcela.Pendente
            };

            // As primeiras "parcelasPagas" parcelas foram pagas no dia do vencimento.
            if (numero <= parcelasPagas)
            {
                parcela.Status = StatusParcela.Paga;
                parcela.DataPagamento = parcela.Vencimento.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);
            }

            compra.Parcelas.Add(parcela);
        }

        return compra;
    }
}
