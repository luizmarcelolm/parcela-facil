namespace ParcelaFacil.Api.Models;

// Status salvo no banco. "Atrasada" não fica aqui: é calculada
// (Status = Pendente e Vencimento < hoje).
public enum StatusParcela
{
    Pendente,
    Paga
}
