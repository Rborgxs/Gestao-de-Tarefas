using Microsoft.AspNetCore.Identity;
using Sprint3.DTOs;
using Sprint3.Services;
using Sprint3.Repositories;
using Sprint3.Models;

namespace Sprint3.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly ITokenService _tokens;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public AuthService(IUsuarioRepository usuarios, ITokenService tokens)
    {
        _usuarios = usuarios;
        _tokens = tokens;
    }

    public async Task<UsuarioRespostaDto> RegistrarAsync(UsuarioCadastroDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _usuarios.EmailExisteAsync(email))
            throw new ConflitoException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            Senha = string.Empty,
            Ativo = true,
            DataCriacao = DateTime.UtcNow
        };

        usuario.Senha = _hasher.HashPassword(usuario, dto.Senha);

        await _usuarios.AdicionarAsync(usuario);
        return usuario.ParaResposta();
    }

    public async Task<LoginRespostaDto> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(dto.Email.Trim().ToLowerInvariant());

        if (usuario is null ||
            _hasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha) == PasswordVerificationResult.Failed)
            throw new NaoAutorizadoException("E-mail ou senha inválidos.");

        if (!usuario.Ativo)
            throw new AcessoNegadoException("Usuário inativo.");

        var (token, expiraEm) = _tokens.GerarToken(usuario);
        return new LoginRespostaDto { Token = token, ExpiraEm = expiraEm, Usuario = usuario.ParaResposta() };
    }

    public async Task<UsuarioRespostaDto> ObterUsuarioAsync(int usuarioId)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
                      ?? throw new NaoEncontradoException("Usuário não encontrado.");
        return usuario.ParaResposta();
    }
}
