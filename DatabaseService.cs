using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GraphApp
{
    public static class DatabaseService
    {
        private static string connectionString = "Host=localhost;Username=postgres;Password=postgres;Database=graphdb";

        public static async Task InitializeDatabaseAsync()
        {
            try
            {
                await using var conn = new NpgsqlConnection("Host=localhost;Username=postgres;Password=postgres");
                await conn.OpenAsync();

                var checkDbQuery = "SELECT 1 FROM pg_database WHERE datname = 'graphdb'";
                await using var checkCmd = new NpgsqlCommand(checkDbQuery, conn);
                var exists = await checkCmd.ExecuteScalarAsync();

                if (exists == null)
                {
                    await using var createDbCmd = new NpgsqlCommand("CREATE DATABASE graphdb", conn);
                    await createDbCmd.ExecuteNonQueryAsync();
                }

                await using var dbConn = new NpgsqlConnection(connectionString);
                await dbConn.OpenAsync();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS graphs (
                        id SERIAL PRIMARY KEY,
                        function_type VARCHAR(20) NOT NULL,
                        coefficient DOUBLE PRECISION NOT NULL,
                        x_min DOUBLE PRECISION NOT NULL,
                        x_max DOUBLE PRECISION NOT NULL,
                        start_time TIMESTAMP NOT NULL,
                        data_points TEXT NOT NULL
                    );
                    
                    CREATE INDEX IF NOT EXISTS idx_start_time ON graphs(start_time DESC);
                ";

                await using var createTableCmd = new NpgsqlCommand(createTableQuery, dbConn);
                await createTableCmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка инициализации БД: {ex.Message}");
            }
        }

        public static async Task SaveGraphAsync(GraphData graph)
        {
            try
            {
                await using var conn = new NpgsqlConnection(connectionString);
                await conn.OpenAsync();

                string query = @"
                    INSERT INTO graphs (function_type, coefficient, x_min, x_max, start_time, data_points)
                    VALUES (@function_type, @coefficient, @x_min, @x_max, @start_time, @data_points)
                ";

                await using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@function_type", graph.FunctionType);
                cmd.Parameters.AddWithValue("@coefficient", graph.Coefficient);
                cmd.Parameters.AddWithValue("@x_min", graph.XMin);
                cmd.Parameters.AddWithValue("@x_max", graph.XMax);
                cmd.Parameters.AddWithValue("@start_time", graph.StartTime);
                cmd.Parameters.AddWithValue("@data_points", graph.DataPoints);

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}");
            }
        }

        public static async Task<List<GraphData>> GetHistoryAsync(int limit = 20)
        {
            var history = new List<GraphData>();

            try
            {
                await using var conn = new NpgsqlConnection(connectionString);
                await conn.OpenAsync();

                string query = @"
                    SELECT id, function_type, coefficient, x_min, x_max, start_time, data_points
                    FROM graphs
                    ORDER BY start_time DESC
                    LIMIT @limit
                ";

                await using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@limit", limit);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    history.Add(new GraphData
                    {
                        Id = reader.GetInt32(0),
                        FunctionType = reader.GetString(1),
                        Coefficient = reader.GetDouble(2),
                        XMin = reader.GetDouble(3),
                        XMax = reader.GetDouble(4),
                        StartTime = reader.GetDateTime(5),
                        DataPoints = reader.GetString(6)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки истории: {ex.Message}");
            }

            return history;
        }
    }
}