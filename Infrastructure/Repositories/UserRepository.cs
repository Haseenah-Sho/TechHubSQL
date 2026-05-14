using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Misc;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Context;

namespace TechHubSql.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddCurrentUserToDb(string email)
        {
            AdoTechHubContext.CurrentLoggedInEmail = email;
        }

        public void AddToDb(User user)
        {
            using (var connection = context.CreateConnection())
            {
                connection.Open();
                var query = File.ReadAllText(@"Querries\User\AddToDb.sql");
                var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@Password", user.Password);
                command.Parameters.AddWithValue("@Role", user.Role);
                command.ExecuteNonQuery();
            }
        }

        public string GetCurrentUser()
        {
            return AdoTechHubContext.CurrentLoggedInEmail;
        }

        public User? GetUser(string email)
        {
            using (var connection = context.CreateConnection())
            {
                connection.Open();
                var query = File.ReadAllText(@"Querries\User\GetUser.sql");
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Email = reader.GetString(1),
                            Password = reader.GetString(2),
                            Role = reader.GetString(3),
                            IsDeleted = reader.GetBoolean(4)
                        };
                    }
                    return null;
                    
                }
                
            }
        }

        public bool IsExist(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\User\GetUser.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return true;
                    }
                    return false;
                }
            }
        }
    }
}