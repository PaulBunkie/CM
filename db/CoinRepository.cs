using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMonitor.db
{
    public class CoinRepository
    {
        private readonly Database _db;

        public CoinRepository(Database db)
        {
            _db = db;
        }

        // -----------------------------
        // ADD
        // -----------------------------
        public long AddCoin(CoinModel coin)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                string sql = @"
                INSERT INTO Coins
                (Symbol, Description, Comment, Price, AlertPrice, ExchangeId, ImagePath,
                 Type, Direction, Status, CreatedDate, LastDate, AlertDate)
                VALUES
                (@Symbol, @Description, @Comment, @Price, @AlertPrice, @ExchangeId, @ImagePath,
                 @Type, @Direction, @Status, @CreatedDate, @LastDate, @AlertDate)
                RETURNING Id;
            ";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Symbol", coin.Symbol);
                    cmd.Parameters.AddWithValue("@Description", coin.Description);
                    cmd.Parameters.AddWithValue("@Comment", coin.Comment);
                    cmd.Parameters.AddWithValue("@Price", coin.Price);
                    cmd.Parameters.AddWithValue("@AlertPrice", coin.AlertPrice);
                    cmd.Parameters.AddWithValue("@ExchangeId", coin.ExchangeId);
                    cmd.Parameters.AddWithValue("@ImagePath", coin.ImagePath);

                    cmd.Parameters.AddWithValue("@Type", (int)coin.Type);
                    cmd.Parameters.AddWithValue("@Direction", (int)coin.Direction);
                    cmd.Parameters.AddWithValue("@Status", (int)coin.Status);

                    cmd.Parameters.AddWithValue("@CreatedDate", coin.CreatedDate);
                    cmd.Parameters.AddWithValue("@LastDate", coin.LastDate);
                    cmd.Parameters.AddWithValue("@AlertDate", coin.AlertDate);

                    return (long)cmd.ExecuteScalar();
                }
            }
        }

        // -----------------------------
        // UPDATE
        // -----------------------------
        public void UpdateCoin(CoinModel coin)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                string sql = @"
                UPDATE Coins SET
                    Symbol = @Symbol,
                    Description = @Description,
                    Comment = @Comment,
                    Price = @Price,
                    AlertPrice = @AlertPrice,
                    ExchangeId = @ExchangeId,
                    ImagePath = @ImagePath,
                    Type = @Type,
                    Direction = @Direction,
                    Status = @Status,
                    LastDate = @LastDate,
                    AlertDate = @AlertDate
                WHERE Id = @Id;
            ";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Symbol", coin.Symbol);
                    cmd.Parameters.AddWithValue("@Description", coin.Description);
                    cmd.Parameters.AddWithValue("@Comment", coin.Comment);
                    cmd.Parameters.AddWithValue("@Price", coin.Price);
                    cmd.Parameters.AddWithValue("@AlertPrice", coin.AlertPrice);
                    cmd.Parameters.AddWithValue("@ExchangeId", coin.ExchangeId);
                    cmd.Parameters.AddWithValue("@ImagePath", coin.ImagePath);

                    cmd.Parameters.AddWithValue("@Type", (int)coin.Type);
                    cmd.Parameters.AddWithValue("@Direction", (int)coin.Direction);
                    cmd.Parameters.AddWithValue("@Status", (int)coin.Status);

                    cmd.Parameters.AddWithValue("@LastDate", coin.LastDate);
                    cmd.Parameters.AddWithValue("@AlertDate", coin.AlertDate);

                    cmd.Parameters.AddWithValue("@Id", coin.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // -----------------------------
        // SOFT DELETE (Status = 3)
        // -----------------------------
        public void SoftDeleteCoin(long id)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "UPDATE Coins SET Status = 3 WHERE Id = @Id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // -----------------------------
        // GET ONE
        // -----------------------------
        public CoinModel GetCoin(long id)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Coins WHERE Id = @Id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return ReadCoin(reader);
                    }
                }
            }
        }

        // -----------------------------
        // GET ALL
        // -----------------------------
        public List<CoinModel> GetAllCoins()
        {
            var list = new List<CoinModel>();

            using (var conn = _db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Coins ORDER BY Id DESC;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadCoin(reader));
                }
            }

            return list;
        }

        // -----------------------------
        // HELPER: MAP READER → MODEL
        // -----------------------------
        private CoinModel ReadCoin(SQLiteDataReader r)
        {
            return new CoinModel
            {
                Id = (long)r["Id"],
                Symbol = r["Symbol"]?.ToString(),
                Description = r["Description"]?.ToString(),
                Comment = r["Comment"]?.ToString(),

                Price = Convert.ToDecimal(r["Price"]),
                AlertPrice = Convert.ToDecimal(r["AlertPrice"]),

                ExchangeId = Convert.ToInt32(r["ExchangeId"]),
                ImagePath = r["ImagePath"]?.ToString(),

                Type = (AlertType) Convert.ToInt32(r["Type"]),
                Direction = (AlertDirection)Convert.ToInt32(r["Direction"]),
                Status = (AlertStatus)Convert.ToInt32(r["Status"]),

                CreatedDate = r["CreatedDate"]?.ToString(),
                LastDate = r["LastDate"]?.ToString(),
                AlertDate = r["AlertDate"]?.ToString()
            };
        }
    }
}
