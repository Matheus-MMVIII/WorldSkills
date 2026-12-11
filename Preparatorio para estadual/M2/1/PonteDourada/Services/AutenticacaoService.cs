using System.Security.Cryptography;
using System.Text;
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
}