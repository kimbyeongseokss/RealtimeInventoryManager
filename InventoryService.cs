using Microsoft.Data.Sqlite;
using System;
using System.Data;

namespace RealtimeInventoryManager
{
    public class InventoryService
    {
        public bool Login(string userId, string password, out string role)
        {
            role = "";
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Role FROM Users WHERE UserId=$userId AND Password=$password";
            cmd.Parameters.AddWithValue("$userId", userId); cmd.Parameters.AddWithValue("$password", password);
            var result = cmd.ExecuteScalar();
            if (result == null) return false;
            role = result.ToString() ?? ""; return true;
        }
        public DataTable GetItems(string keyword = "", string orderBy = "ItemCode")
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            string safeOrder = orderBy switch { "ItemName" => "ItemName", "Quantity" => "Quantity", "Category" => "Category", _ => "ItemCode" };
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $@"SELECT ItemCode AS '품목코드', ItemName AS '품목명', Category AS '카테고리', Quantity AS '현재수량', Threshold AS '임계수량', CASE WHEN Quantity <= Threshold THEN '부족' ELSE '정상' END AS '상태' FROM Items WHERE ItemCode LIKE $keyword OR ItemName LIKE $keyword OR Category LIKE $keyword ORDER BY {safeOrder}";
            cmd.Parameters.AddWithValue("$keyword", "%" + keyword + "%");
            var dt = new DataTable(); using var reader = cmd.ExecuteReader(); dt.Load(reader); return dt;
        }
        public void AddItem(string code, string name, string category, int quantity, int threshold)
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Items(ItemCode, ItemName, Category, Quantity, Threshold) VALUES($code,$name,$category,$quantity,$threshold)";
            cmd.Parameters.AddWithValue("$code", code); cmd.Parameters.AddWithValue("$name", name); cmd.Parameters.AddWithValue("$category", category); cmd.Parameters.AddWithValue("$quantity", quantity); cmd.Parameters.AddWithValue("$threshold", threshold);
            cmd.ExecuteNonQuery(); CheckLowStock(code);
        }
        public void UpdateItem(string code, string name, string category, int quantity, int threshold)
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Items SET ItemName=$name, Category=$category, Quantity=$quantity, Threshold=$threshold WHERE ItemCode=$code";
            cmd.Parameters.AddWithValue("$code", code); cmd.Parameters.AddWithValue("$name", name); cmd.Parameters.AddWithValue("$category", category); cmd.Parameters.AddWithValue("$quantity", quantity); cmd.Parameters.AddWithValue("$threshold", threshold);
            cmd.ExecuteNonQuery(); CheckLowStock(code);
        }
        public void DeleteItem(string code)
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            using var cmd = conn.CreateCommand(); cmd.CommandText = "DELETE FROM Items WHERE ItemCode=$code"; cmd.Parameters.AddWithValue("$code", code); cmd.ExecuteNonQuery();
        }
        public void InStock(string code, int quantity)
        {
            if (quantity <= 0) throw new Exception("입고 수량은 1 이상이어야 합니다.");
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var tran = conn.BeginTransaction();
            using var update = conn.CreateCommand(); update.Transaction = tran; update.CommandText = "UPDATE Items SET Quantity = Quantity + $quantity WHERE ItemCode=$code"; update.Parameters.AddWithValue("$quantity", quantity); update.Parameters.AddWithValue("$code", code);
            if (update.ExecuteNonQuery() == 0) throw new Exception("품목코드가 존재하지 않습니다.");
            InsertTransaction(conn, tran, code, "입고", quantity); tran.Commit(); CheckLowStock(code);
        }
        public void OutStock(string code, int quantity)
        {
            if (quantity <= 0) throw new Exception("출고 수량은 1 이상이어야 합니다.");
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open();
            using var check = conn.CreateCommand(); check.CommandText = "SELECT Quantity FROM Items WHERE ItemCode=$code"; check.Parameters.AddWithValue("$code", code);
            var currentObj = check.ExecuteScalar(); if (currentObj == null) throw new Exception("품목코드가 존재하지 않습니다.");
            int current = Convert.ToInt32(currentObj); if (current < quantity) throw new Exception("현재 재고보다 많은 수량은 출고할 수 없습니다.");
            using var tran = conn.BeginTransaction(); using var update = conn.CreateCommand(); update.Transaction = tran;
            update.CommandText = "UPDATE Items SET Quantity = Quantity - $quantity WHERE ItemCode=$code"; update.Parameters.AddWithValue("$quantity", quantity); update.Parameters.AddWithValue("$code", code); update.ExecuteNonQuery();
            InsertTransaction(conn, tran, code, "출고", quantity); tran.Commit(); CheckLowStock(code);
        }
        private void InsertTransaction(SqliteConnection conn, SqliteTransaction tran, string code, string type, int quantity)
        {
            using var cmd = conn.CreateCommand(); cmd.Transaction = tran;
            cmd.CommandText = "INSERT INTO Transactions(ItemCode, Type, Quantity, TransactionDate) VALUES($code,$type,$quantity,$date)";
            cmd.Parameters.AddWithValue("$code", code); cmd.Parameters.AddWithValue("$type", type); cmd.Parameters.AddWithValue("$quantity", quantity); cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); cmd.ExecuteNonQuery();
        }
        public DataTable GetTransactions()
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id AS '번호', ItemCode AS '품목코드', Type AS '구분', Quantity AS '수량', TransactionDate AS '처리일시' FROM Transactions ORDER BY Id DESC";
            var dt = new DataTable(); using var reader = cmd.ExecuteReader(); dt.Load(reader); return dt;
        }
        public DataTable GetLowStockItems()
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT ItemCode AS '품목코드', ItemName AS '품목명', Category AS '카테고리', Quantity AS '현재수량', Threshold AS '임계수량' FROM Items WHERE Quantity <= Threshold ORDER BY Quantity ASC";
            var dt = new DataTable(); using var reader = cmd.ExecuteReader(); dt.Load(reader); return dt;
        }
        public int CountItems(){ using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var cmd = conn.CreateCommand(); cmd.CommandText = "SELECT COUNT(*) FROM Items"; return Convert.ToInt32(cmd.ExecuteScalar()); }
        public int CountLowStock(){ using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var cmd = conn.CreateCommand(); cmd.CommandText = "SELECT COUNT(*) FROM Items WHERE Quantity <= Threshold"; return Convert.ToInt32(cmd.ExecuteScalar()); }
        private void CheckLowStock(string code)
        {
            using var conn = DatabaseManager.Instance.GetConnection(); conn.Open(); using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT ItemName, Quantity, Threshold FROM Items WHERE ItemCode=$code"; cmd.Parameters.AddWithValue("$code", code);
            using var reader = cmd.ExecuteReader(); if (!reader.Read()) return;
            string name = reader.GetString(0); int quantity = reader.GetInt32(1); int threshold = reader.GetInt32(2);
            if (quantity <= threshold){ reader.Close(); using var insert = conn.CreateCommand(); insert.CommandText = "INSERT INTO Notifications(ItemCode, Message, CreatedAt) VALUES($code,$message,$createdAt)"; insert.Parameters.AddWithValue("$code", code); insert.Parameters.AddWithValue("$message", $"{name} 품목의 재고가 부족합니다. 현재수량: {quantity}, 임계수량: {threshold}"); insert.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); insert.ExecuteNonQuery(); }
        }
    }
}
