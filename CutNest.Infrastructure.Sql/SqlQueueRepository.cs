using CutNest.Core;
using CutNest.Core.Abstractions;
using Microsoft.Data.SqlClient;

namespace CutNest.Infrastructure.Sql
{
    public sealed class SqlQueueRepository : IQueueRepository
    {
        private readonly string _connectionString;

        public SqlQueueRepository(string connectionString) => _connectionString = connectionString;

        public List<QueuedPart> GetQueue(string fabric, string color)
        {
            var result = new List<QueuedPart>();

            using var cn = new SqlConnection(_connectionString);
            cn.Open();

            using var cmd = cn.CreateCommand();
            cmd.CommandText = @"-- your query here";

            // cmd.Parameters.AddWithValue(...)

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // map fields -> QueuedPart
                // result.Add(...)
            }

            return result;
        }
    }
}