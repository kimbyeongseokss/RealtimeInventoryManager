using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace RealtimeInventoryManager
{
    public sealed class DatabaseManager
    {
        private static readonly Lazy<DatabaseManager> _instance = new(() => new DatabaseManager());
        public static DatabaseManager Instance => _instance.Value;
        private readonly string _connectionString;
        private DatabaseManager()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "inventory.db");
            _connectionString = $"Data Source={dbPath}";
        }
        public SqliteConnection GetConnection() => new SqliteConnection(_connectionString);
        public void InitializeDatabase()
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"
CREATE TABLE IF NOT EXISTS Users(UserId TEXT PRIMARY KEY, Password TEXT NOT NULL, Role TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS Items(ItemCode TEXT PRIMARY KEY, ItemName TEXT NOT NULL, Category TEXT NOT NULL, Quantity INTEGER NOT NULL DEFAULT 0, Threshold INTEGER NOT NULL DEFAULT 0);
CREATE TABLE IF NOT EXISTS Transactions(Id INTEGER PRIMARY KEY AUTOINCREMENT, ItemCode TEXT NOT NULL, Type TEXT NOT NULL, Quantity INTEGER NOT NULL, TransactionDate TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS Notifications(Id INTEGER PRIMARY KEY AUTOINCREMENT, ItemCode TEXT NOT NULL, Message TEXT NOT NULL, CreatedAt TEXT NOT NULL, IsRead INTEGER NOT NULL DEFAULT 0);
INSERT OR IGNORE INTO Users(UserId, Password, Role) VALUES('admin', '1234', 'Admin');
INSERT OR IGNORE INTO Users(UserId, Password, Role) VALUES('user', '1234', 'User');
INSERT OR IGNORE INTO Items(ItemCode, ItemName, Category, Quantity, Threshold) VALUES('P001', '볼트', '부품', 50, 10);
INSERT OR IGNORE INTO Items(ItemCode, ItemName, Category, Quantity, Threshold) VALUES('P002', '너트', '부품', 8, 10);
INSERT OR IGNORE INTO Items(ItemCode, ItemName, Category, Quantity, Threshold) VALUES('P003', '케이블', '자재', 30, 5);
";
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
