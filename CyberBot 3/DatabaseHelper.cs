using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace CyberBot
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "server=localhost;database=cyberbot_db;uid=root;pwd=password;port=3306;Connect Timeout=5;";
        public static bool TestConnection()
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"DB Connection Test Failed: {ex.Message}");
                    return false;
                }
            }
        }
        public static DataTable ExecuteRead(string query, MySqlParameter[]? parameters = null)
        {
            var dt = new DataTable();
            using (var conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ActivityLogger.Instance.Log($"DB Error [Read Failure]: {ex.Message}");
                }
            }
            return dt;
        }
        public static int ExecuteNonQuery(string query, MySqlParameter[] parameters)
        {
            int affectedRows = 0;
            using (var conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        affectedRows = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    ActivityLogger.Instance.Log($"DB Error [Write Failure]: {ex.Message}");
                    throw; // Escalate exception to view layer for visual message alerts
                }
            }
            return affectedRows;
        }
    }
}