using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using OfficeResources.Repository;

public abstract class BaseRepository<TObj, TFilter, TUpdate> : IBaseRepository<TObj, TFilter, TUpdate>
{
    protected abstract string GetTableName();
    protected abstract string[] GetColumns();
    protected abstract TObj MapEntity(SqlDataReader reader);

    public virtual async Task<int> CreateAsync(TObj entity)
    {
        using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
        using SqlCommand command = connection.CreateCommand();

        var properties = typeof(TObj).GetProperties()
            .Where(p => p.Name != "Id")
            .ToList();

        string columns = string.Join(", ", properties.Select(p => p.Name));
        string parameters = string.Join(", ", properties.Select(p => "@" + p.Name));

        command.CommandText = $@"INSERT INTO {GetTableName()} ({columns}) 
                              VALUES ({parameters});
                              SELECT CAST(SCOPE_IDENTITY() as int)";

        foreach (var prop in properties)
        {
            command.Parameters.AddWithValue("@" + prop.Name, prop.GetValue(entity) ?? DBNull.Value);
        }

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task<TObj> RetrieveAsync(int id)
    {
        using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $@"SELECT {string.Join(", ", GetColumns())} 
                              FROM {GetTableName()} 
                              WHERE Id = @Id";
        command.Parameters.AddWithValue("@Id", id);

        using SqlDataReader reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapEntity(reader);
        }

        throw new KeyNotFoundException($"{GetTableName()} with ID {id} not found");
    }

    public async IAsyncEnumerable<TObj> RetrieveCollectionAsync(TFilter filter = default)
    {
        using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
        using SqlCommand command = connection.CreateCommand();

        var whereClauses = new List<string>();
        var parameters = new List<SqlParameter>();

        if (filter != null)
        {
            foreach (var prop in typeof(TFilter).GetProperties())
            {
                var value = prop.GetValue(filter);
                if (value != null)
                {
                    string paramName = "@" + prop.Name;

                    if (prop.Name.EndsWith("Contains"))
                    {
                        string columnName = prop.Name.Replace("Contains", "");
                        whereClauses.Add($"{columnName} LIKE {paramName}");
                        parameters.Add(new SqlParameter(paramName, $"%{value}%"));
                    }
                    else if (prop.Name.EndsWith("GreaterThan"))
                    {
                        string columnName = prop.Name.Replace("GreaterThan", "");
                        whereClauses.Add($"{columnName} > {paramName}");
                        parameters.Add(new SqlParameter(paramName, value));
                    }
                    else if (prop.Name.EndsWith("LessThan"))
                    {
                        string columnName = prop.Name.Replace("LessThan", "");
                        whereClauses.Add($"{columnName} < {paramName}");
                        parameters.Add(new SqlParameter(paramName, value));
                    }
                    else
                    {
                        whereClauses.Add($"{prop.Name} = {paramName}");
                        parameters.Add(new SqlParameter(paramName, value));
                    }
                }
            }
        }

        string whereClause = whereClauses.Any() ? " WHERE " + string.Join(" AND ", whereClauses) : "";
        command.CommandText = $@"SELECT {string.Join(", ", GetColumns())} 
                              FROM {GetTableName()}{whereClause}";

        command.Parameters.AddRange(parameters.ToArray());

        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            yield return MapEntity(reader);
        }
    }

    public async Task<bool> UpdateAsync(int id, TUpdate update)
    {
        using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
        using SqlCommand command = connection.CreateCommand();

        var properties = typeof(TUpdate).GetProperties()
            .Where(p => p.GetValue(update) != null)
            .ToList();

        if (!properties.Any())
        {
            return false;
        }

        string setClause = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));

        command.CommandText = $@"UPDATE {GetTableName()} 
                              SET {setClause}
                              WHERE Id = @Id";

        command.Parameters.AddWithValue("@Id", id);
        foreach (var prop in properties)
        {
            command.Parameters.AddWithValue("@" + prop.Name, prop.GetValue(update));
        }

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $@"DELETE FROM {GetTableName()} WHERE Id = @Id";
        command.Parameters.AddWithValue("@Id", id);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public Task<TObj?> GetAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TObj>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TObj>> GetFilteredAsync(TFilter filter)
    {
        throw new NotImplementedException();
    }
}