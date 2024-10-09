using System;
using System.Data;
using System.Data.SqlClient;

namespace Harborline.DataAccess
{
    public sealed class SqlGateway : IDisposable
    {
        private readonly SqlConnection _connection;

        public SqlGateway(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
            _connection.Open();
        }

        public int Execute(string commandText, object parameters)
        {
            using (var command = new SqlCommand(commandText, _connection))
            {
                command.CommandType = commandText.StartsWith("dbo.", StringComparison.OrdinalIgnoreCase)
                    ? CommandType.StoredProcedure
                    : CommandType.Text;

                if (parameters != null)
                {
                    foreach (var property in parameters.GetType().GetProperties())
                    {
                        command.Parameters.AddWithValue("@" + property.Name, property.GetValue(parameters));
                    }
                }

                return command.ExecuteNonQuery();
            }
        }

        public DataTable Query(string commandText)
        {
            var table = new DataTable();
            using (var adapter = new SqlDataAdapter(commandText, _connection))
            {
                adapter.Fill(table);
            }

            return table;
        }

        public void Dispose()
        {
            _connection.Dispose();
        }
    }
}
