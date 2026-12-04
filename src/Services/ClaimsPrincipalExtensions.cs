using System.Security.Claims;
using Sprint3.Services;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Sprint3.Services;

public static class ClaimsPrincipalExtensions
{
    public static int ObterUsuarioId(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? usuario.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(valor, out var id))
            throw new NaoAutorizadoException("Token inválido.");

        return id;
    }
}
