using System;
using System.Data.SQLite;
using System.IO;

namespace CryptoMonitor.db
{
    public class Database
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public Database(string dbFileName = "data.db")
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbFileName);
            _connectionString = $"Data Source={_dbPath};Version=3;";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
                SQLiteConnection.CreateFile(_dbPath);

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS Coins (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    Symbol          TEXT NOT NULL,
                    Description     TEXT,
                    Comment         TEXT,
                    Price           REAL,
                    AlertPrice      REAL,
                    ExchangeId      INTEGER NOT NULL,
                    ImagePath       TEXT,

                    Type            INTEGER NOT NULL,     -- 0 = trigger, 1 = limit
                    Direction       INTEGER NOT NULL,     -- 0 = long, 1 = short
                    Status          INTEGER NOT NULL,     -- 1 = active, 0 = noActive, 3 = deleted

                    CreatedDate     TEXT,
                    LastDate        TEXT,
                    AlertDate       TEXT
                );
            ";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}
