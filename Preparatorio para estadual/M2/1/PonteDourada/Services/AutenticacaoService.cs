using System.Security.Cryptography;
using System.Text;
using PonteDourada.Models;
using PonteDourada.Repositories;

namespace PonteDourada.Services;

public class AutenticacaoService
{
    private readonly UsuarioRepository _repository;

    public AutenticacaoService()
    {
        _repository = new UsuarioRepository();
    }

    public static string GerarHash(string senha)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(senha);

        byte[] hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }

    public Usuario? Autenticar(string login, string senha)
    {
        Usuario? usuario = _repository.BuscarPorLogin(login);

        if (usuario == null)
            return null;

        string hashInformado = GerarHash(senha);

        if (!string.Equals(hashInformado, usuario.SenhaHash, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return usuario;
    }
}