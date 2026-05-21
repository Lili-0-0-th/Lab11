using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Lab11
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=laboratorium.db";
        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Probek (
                        Id TEXT PRIMARY KEY,
                        Name TEXT NOT NULL,
                        Type TEXT NOT NULL,
                        CollectionDate TEXT NOT NULL,
                        Description TEXT
                    );";

                using (var command = new SqliteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AddSample(Probka sample)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string insertQuery = @"
                    INSERT INTO Probek (Id, Name, Type, CollectionDate, Description) 
                    VALUES ($id, $name, $type, $date, $desc);";

                using (var command = new SqliteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("$id", sample.Id);
                    command.Parameters.AddWithValue("$name", sample.Name);
                    command.Parameters.AddWithValue("$type", sample.Type);
                    command.Parameters.AddWithValue("$date", sample.CollectionDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("$desc", (object)sample.Description ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Probka> GetSamples(string searchQuery = "", string filterType = "Wszystkie")
        {
            var samples = new List<Probka>();

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string selectQuery = "SELECT Id, Name, Type, CollectionDate, Description FROM Probek WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    selectQuery += " AND (Id LIKE $search OR Name LIKE $search)";
                }

                if (filterType != "Wszystkie")
                {
                    selectQuery += " AND Type = $type";
                }

                using (var command = new SqliteCommand(selectQuery, connection))
                {
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                        command.Parameters.AddWithValue("$search", $"%{searchQuery}%");

                    if (filterType != "Wszystkie")
                        command.Parameters.AddWithValue("$type", filterType);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            samples.Add(new Probka
                            {
                                Id = reader.GetString(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                CollectionDate = DateTime.Parse(reader.GetString(3)),
                                Description = reader.IsDBNull(4) ? "" : reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return samples;
        }

        public static void UpdateSample(Probka sample)
        {
            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                connection.Open();
                string updateQuery = @"
            UPDATE Probek 
            SET Name = $name, Type = $type, CollectionDate = $date, Description = $desc 
            WHERE Id = $id;";

                using (var command = new Microsoft.Data.Sqlite.SqliteCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("$id", sample.Id);
                    command.Parameters.AddWithValue("$name", sample.Name);
                    command.Parameters.AddWithValue("$type", sample.Type);
                    command.Parameters.AddWithValue("$date", sample.CollectionDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("$desc", (object)sample.Description ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
