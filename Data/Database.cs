using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using FinanceTracker.Models;

namespace FinanceTracker.Data
{
    public static class Database
    {
        private const string Connection = "Data Source=finance.db";

        public static void Init()
        {
            using var conn = new SqliteConnection(Connection);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Amount REAL,
                Category TEXT,
                Type TEXT,
                Date TEXT
            );";
            cmd.ExecuteNonQuery();
        }

        public static void Add(Transaction t)
        {
            using var conn = new SqliteConnection(Connection);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"INSERT INTO Transactions (Amount, Category, Type, Date)
              VALUES ($a, $c, $t, $d)";
            cmd.Parameters.AddWithValue("$a", t.Amount);
            cmd.Parameters.AddWithValue("$c", t.Category);
            cmd.Parameters.AddWithValue("$t", t.Type);
            cmd.Parameters.AddWithValue("$d", t.Date.ToString("s"));
            cmd.ExecuteNonQuery();
        }

        public static List<Transaction> GetAll()
        {
            var list = new List<Transaction>();
            using var conn = new SqliteConnection(Connection);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Transactions";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Transaction
                {
                    Id = reader.GetInt32(0),
                    Amount = reader.GetDouble(1),
                    Category = reader.GetString(2),
                    Type = reader.GetString(3),
                    Date = System.DateTime.Parse(reader.GetString(4))
                });
            }
            return list;
        }
    }
}
