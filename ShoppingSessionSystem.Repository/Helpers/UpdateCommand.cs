using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Helpers
{
    public class UpdateCommand : IDisposable
    {
        private List<string> _setClauses = new List<string>();
        private SqlCommand _sqlCommand;
        private readonly string _idDbFieldName;
        private readonly int _idDbFieldValue;

        public UpdateCommand(
            SqlConnection sqlConnection,
            string tableName,
            string idDbFieldName,
            int idDbFieldValue)
        {
            _sqlCommand = sqlConnection.CreateCommand();
            _sqlCommand.CommandText = $"UPDATE {tableName}";
            _idDbFieldName = idDbFieldName;
            _idDbFieldValue = idDbFieldValue;
        }

        public void AddSetClause(string dbFieldName, object dbFieldValue)
        {
            if (dbFieldValue != null)
            {
                _setClauses.Add($"{dbFieldName} = @{dbFieldName}");
                _sqlCommand.Parameters.AddWithValue($"@{dbFieldName}", dbFieldValue);
            }
        }

        public async Task<int> ExecuteNonQueryAsync()
        {
            if (_setClauses.Count == 0)
            {
                throw new InvalidOperationException("No fields to update. At least one field must be specified.");
            }

            _sqlCommand.CommandText += $@"
            SET {string.Join(", ", _setClauses)}
            WHERE {_idDbFieldName} = @{_idDbFieldName}";

            _sqlCommand.Parameters.AddWithValue($"@{_idDbFieldName}", _idDbFieldValue);

            using var transaction = _sqlCommand.Connection.BeginTransaction();
            _sqlCommand.Transaction = transaction;

            try
            {
                int rowsAffected = await _sqlCommand.ExecuteNonQueryAsync();

                if (rowsAffected != 1)
                {
                    throw new Exception($"Expected to update 1 row, but {rowsAffected} rows were affected.");
                }

                transaction.Commit();
                return rowsAffected;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Dispose()
        {
            _sqlCommand?.Dispose();
        }
    }

}
