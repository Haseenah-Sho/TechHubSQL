using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Context;

namespace TechHubSql.Infrastructure.Repositories
{
    public class GuardianRepository : IGuardianRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Guardian guardian)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Guardian\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Name", guardian.Name);
                    command.Parameters.AddWithValue(@"Email", guardian.Email);
                    command.Parameters.AddWithValue(@"PhoneNo", guardian.PhoneNo);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool CheckEmail(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Guardian\GetGuardian.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return true;
                    }
                    return false;
                }
            }
        }

        public Guardian? GetGuardian(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Guardian\GetGuardian.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        Guardian guardian = new Guardian()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            PhoneNo = reader.GetString(3),
                            IsDeleted = reader.GetBoolean(4)
                        };
                    }
                    return null;
                }
            }
        }

        public ICollection<Guardian>? GetGuardians()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Guardian> guardians = new List<Guardian>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Guardian\GetGuardians.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Guardian guardian = new Guardian()
                    {
                        Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            PhoneNo = reader.GetString(3),
                            IsDeleted = reader.GetBoolean(4)
                    };
                    guardians.Add(guardian);
                }
                return guardians;
            }
        }
    }
}