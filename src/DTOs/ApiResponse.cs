using System.Text.Json.Serialization;

namespace Sprint3.DTOs;

public class ApiResponse<T>
{
    public bool Sucesso { get; init; }
    public string Mensagem { get; init; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Dados { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Erros { get; init; }

    public static ApiResponse<T> Ok(T dados, string mensagem = "Operação realizada com sucesso.")
        => new() { Sucesso = true, Mensagem = mensagem, Dados = dados };
}

public static class ApiResponse
{
    public static ApiResponse<object> Erro(string mensagem, IEnumerable<string>? erros = null)
        => new() { Sucesso = false, Mensagem = mensagem, Erros = erros?.ToList() };
}
