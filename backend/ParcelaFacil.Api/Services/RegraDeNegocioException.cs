namespace ParcelaFacil.Api.Services;

// Erro de regra de negócio ou de dado inválido (ex.: 13 parcelas, curso inexistente).
// O controller captura este erro e responde 400 com a mensagem.
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem)
    {
    }
}
