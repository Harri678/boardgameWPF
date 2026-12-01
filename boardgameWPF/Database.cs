using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace boardgameWPF
{
    internal class Database
    {
        private const string ConnectionString = "Server=localhost; Database= boargamedb; Uid=root; Pwd=";

        public static List<Boardgame> GetBoardgames()
        {
            var boardgames = new List<Boardgame>();

            using(var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string querry = "SELECT * FROM boardgames";

                using (var cmd = new MySqlCommand(querry, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        string category = reader.GetString("category");
                        int players = reader.GetInt32("players");

                        boardgames.Add(new Boardgame(id, name, category, players));
                    }
                }
            }
            return boardgames;
        }

        public static void AddBoardGame(string name, string category, int players)
        {
            using( var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string query = "INSERT INTO boardgames (name, category, players) VALUES (@name, @category, @players)";

                using(var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("name", name);
                    cmd.Parameters.AddWithValue("category", category);
                    cmd.Parameters.AddWithValue("players", players);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<string> GetCategories()
        {
            List<string> categories = new List<string>();

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string query = "SELECT DISTINCT category FROM boardgames";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(reader.GetString("category"));
                    }
                }
            }

            return categories;
        }
    }
}
