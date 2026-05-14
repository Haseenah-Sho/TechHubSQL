using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using TechHubSql.Presentation;

namespace TechHubSql.Infrastructure.Context
{
    public class AdoTechHubContext 
    {
        public void Run()
        {
            CreateSchema();
            CreateTable(@"Querries\Tables\batchTable.sql");
            CreateTable(@"Querries\Tables\languageTable.sql");
            CreateTable(@"Querries\Tables\userTable.sql");
            CreateTable(@"Querries\Tables\instructorTable.sql");
            CreateTable(@"Querries\Tables\guardianTable.sql");
            CreateTable(@"Querries\Tables\studentTable.sql");
            CreateTable(@"Querries\Tables\assignmentTable.sql");
            CreateTable(@"Querries\Tables\submissionTable.sql");
            SeedUser();
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(AppSettings.connectionString2);
        }

        public void CreateSchema()
        {
            using (var connection = new MySqlConnection(AppSettings.connectionString))
            {
                connection.Open();
                var query = File.ReadAllText(@"Querries\Tables\createSchema.sql");
                var command = new MySqlCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }

        public void CreateTable(string path)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                var query = File.ReadAllText(path);
                var command = new MySqlCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }

        public void SeedUser()
        {
            using (var connection = CreateConnection())
            {
                connection.Open();

                var checkQuery = "SELECT COUNT(*) FROM users";
                using var command = new MySqlCommand(checkQuery, connection);
                int a = Convert.ToInt32(command.ExecuteScalar());

                if (a < 1)
                {
                    var query = @"insert into users (Email, Password, Role, IsDeleted) VALUES (@Email, @Password, @Role, 0);";

                    using var com = new MySqlCommand(query, connection);

                    com.Parameters.AddWithValue("@Email", "admin@gmail.com");
                    com.Parameters.AddWithValue("@Password", "admin");
                    com.Parameters.AddWithValue("@Role", "app_MD");

                    com.ExecuteNonQuery();
                }
            }
            
        }

        public static string CurrentLoggedInEmail = "";
    }
}