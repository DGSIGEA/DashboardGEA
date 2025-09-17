namespace IndicadoresNetCore.Interfaces
{
    public interface IDatabaseService
    {
        Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, string connectionString, Dictionary<string, object>? parms = null) where T : new();
        Task<T> QueryScalarAsync<T>(string storedProcedure, string connectionString, Dictionary<string, object>? parms = null) where T : notnull;
        Task<bool> QueryBool(string storedProcedure, string connectionString, Dictionary<string, object>? parms = null);

    }
}
