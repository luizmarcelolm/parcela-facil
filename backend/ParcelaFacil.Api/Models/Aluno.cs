namespace ParcelaFacil.Api.Models;

// Tabela Alunos.
public class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // Só números. Único no banco (índice configurado no AppDbContext).
    public string Cpf { get; set; } = "";

    public string Email { get; set; } = "";
    public string Telefone { get; set; } = "";

    // Data de cadastro em UTC. Usada em "novos alunos" do dashboard.
    public DateTime CriadoEm { get; set; }

    // Compras deste aluno.
    public List<Compra> Compras { get; set; } = new();
}
