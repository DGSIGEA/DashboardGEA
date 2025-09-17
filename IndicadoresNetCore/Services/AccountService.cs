using IndicadoresNetCore.Interfaces;
using IndicadoresNetCore.Models;

namespace IndicadoresNetCore.Services
{
    public class AccountService
    {
        private IPasswordEncryptorDecryptor _passwordEncryptorDecryptor;
        private IDatabaseService _databaseService;
        public AccountService(IPasswordEncryptorDecryptor password, IDatabaseService database) { 
            _passwordEncryptorDecryptor = password;
            _databaseService = database;
        }

        public async Task<T> Login<T>(LoginViewModel user) where T : new()
        {
            Dictionary<string, object> parms = new Dictionary<string, object>();
            parms.Add("@UserName", user.UserName);
            parms.Add("@Password", _passwordEncryptorDecryptor.Hash(user.Password));
            return (await _databaseService.QueryAsync<T>("SP_UserLogin", "BDGEAConnectionString", parms)).FirstOrDefault(new T());
        }
    }
}
