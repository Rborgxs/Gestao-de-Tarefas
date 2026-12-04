namespace Sprint3.Services;

public abstract class AppException : Exception
{
    public int StatusCode { get; }

    public IReadOnlyList<string> Erros { get; }

    protected AppException(string mensagem, int statusCode, IEnumerable<string>? erros = null)
        : base(mensagem)
    {
        StatusCode = statusCode;
        Erros = erros?.ToList() ?? new List<string>();
    }
}

public class RegraNegocioException : AppException
{
    public RegraNegocioException(string mensagem, IEnumerable<string>? erros = null)
        : base(mensagem, StatusCodes.Status400BadRequest, erros) { }
}

public class NaoAutorizadoException : AppException
{
    public NaoAutorizadoException(string mensagem) : base(mensagem, StatusCodes.Status401Unauthorized) { }
}

public class AcessoNegadoException : AppException
{
    public AcessoNegadoException(string mensagem) : base(mensagem, StatusCodes.Status403Forbidden) { }
}

public class NaoEncontradoException : AppException
{
    public NaoEncontradoException(string mensagem) : base(mensagem, StatusCodes.Status404NotFound) { }
}

public class ConflitoException : AppException
{
    public ConflitoException(string mensagem) : base(mensagem, StatusCodes.Status409Conflict) { }
}
