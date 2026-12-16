namespace ParcelaFacil.Api.Models;

// Tabela Cursos.
public class Curso
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string ImagemUrl { get; set; } = "";

    // Preço em centavos (ex.: R$ 1.200,00 = 120000).
    public int PrecoCentavos { get; set; }

    // Compras feitas deste curso.
    public List<Compra> Compras { get; set; } = new();
}
