using IndicadoresNetCore.Interfaces;
using Microsoft.Data.SqlClient;
using System.Collections;
using System.Data;
using System.Text.Json;

namespace IndicadoresNetCore.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly IConfigurationSection _connectionString;
        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetSection("ConnectionStrings");
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, string connectionString, Dictionary<string, object> parms = null) where T : new()
        {
            List<T> results = new List<T>();

            using SqlConnection connection = new SqlConnection(_connectionString[connectionString]);
            using SqlCommand command = new SqlCommand(storedProcedure, connection);
            command.CommandType = CommandType.StoredProcedure;

            if (parms != null)
            {
                foreach (var parm in parms)
                {
                    command.Parameters.AddWithValue(parm.Key, parm.Value ?? DBNull.Value);
                }
            }

            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            var properties = typeof(T).GetProperties();
            try
            {
                while (await reader.ReadAsync())
                {
                    var item = Activator.CreateInstance<T>();
                    foreach (var property in properties)
                    {
                        try
                        {
                            string propertyName = property.Name;
                            Type type = property.PropertyType;
                            //verificar si alguna propiedad es un IENumerable, para hacer una deserialización JSON.
                            if (type != typeof(string) && (type.IsArray || typeof(IEnumerable).IsAssignableFrom(type)))
                            {
                                //Deserialización de la información.
                                try
                                {
                                    property.SetValue(item, JsonSerializer.Deserialize(reader.GetString(propertyName), type));
                                }
                                catch (Exception ex)
                                {
                                    property.SetValue(item, null);
                                }
                            }
                            else
                            {
                                try
                                {
                                    property.SetValue(item, Convert.ChangeType(reader.GetValue(propertyName), property.PropertyType));
                                }
                                catch (Exception ex)
                                {
                                    property.SetValue(item, null);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            property.SetValue(item, null);
                        }
                    }
                    results.Add(item);
                }
            }
            catch (Exception ex)
            {
                return results;
            }

            return results;
        }

        public async Task<T> QueryScalarAsync<T>(string storedProcedure, string connectionString, Dictionary<string, object> parms = null) where T : notnull
        {
            using SqlConnection connection = new SqlConnection(_connectionString[connectionString]);
            using SqlCommand command = new SqlCommand(storedProcedure, connection);
            command.CommandType = CommandType.StoredProcedure;

            if (parms != null)
            {
                foreach (var parm in parms)
                {
                    command.Parameters.AddWithValue(parm.Key, parm.Value ?? DBNull.Value);
                }
            }


            await connection.OpenAsync();

            try
            {
                object? data = await command.ExecuteScalarAsync();
                return (T)Convert.ChangeType(data, typeof(T));

            }
            catch (Exception ex)
            {
                return default(T);
            }

        }

        public async Task<bool> QueryBool(string storedProcedure, string connectionString, Dictionary<string, object>? parms = null)
        {
            using SqlConnection connection = new SqlConnection(_connectionString[connectionString]);
            using SqlCommand command = new SqlCommand(storedProcedure, connection);
            command.CommandType = CommandType.StoredProcedure;

            if (parms != null)
            {
                foreach (var parm in parms)
                {
                    command.Parameters.AddWithValue(parm.Key, parm.Value ?? DBNull.Value);
                }
            }


            await connection.OpenAsync();
            SqlTransaction transaction = null;
            try
            {
                transaction = connection.BeginTransaction();
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                transaction.Commit();
                return true;

            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return false;
            }
        }
    }
}
