namespace IndicadoresNetCore.Interfaces
{
    public interface IPasswordEncryptorDecryptor
    {
        string Hash(string password);
        bool Verify(string password, string hash);
        string Password(string hash);
    }
}
