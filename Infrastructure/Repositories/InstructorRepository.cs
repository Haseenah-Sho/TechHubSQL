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
    public class InstructorRepository : IInstructorRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Instructor instructor)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Instructor\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Name", instructor.Name);
                    command.Parameters.AddWithValue(@"Email", instructor.Email);
                    command.Parameters.AddWithValue(@"PhoneNo", instructor.PhoneNo);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool CheckEmail(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Instructor\GetInstructor.sql");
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

        public Instructor? GetInstructor(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Instructor\GetInstructor.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return new Instructor()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            PhoneNo =  reader.GetString(3),
                            IsDeleted = reader.IsDBNull(4) ? false : reader.GetBoolean(4)
                        };
                    }
                    return null;
                }
            }
        }

        public ICollection<Instructor>? GetInstructors()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Instructor> instructors = new List<Instructor>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Instructor\GetInstructors.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Instructor instructor = new Instructor()
                    {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            PhoneNo = reader.GetString(3),
                            IsDeleted = reader.IsDBNull(4) ? false : reader.GetBoolean(4)
                    };
                    instructors.Add(instructor);
                }
                return instructors;
            }
        }
    }
}