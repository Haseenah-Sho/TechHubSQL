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
    public class StudentRepository : IStudentRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Student student)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Student\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Name", student.Name);
                    command.Parameters.AddWithValue(@"Email", student.Email);
                    command.Parameters.AddWithValue(@"PhoneNo", student.PhoneNo);
                    command.Parameters.AddWithValue(@"Address", student.Address);
                    command.Parameters.AddWithValue(@"BatchId", student.BatchId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Student? GetStudent(string email)
{
    using (MySqlConnection connection = context.CreateConnection())
    {
        connection.Open();
        string query = File.ReadAllText(@"Querries\Student\GetStudent.sql");
        using (MySqlCommand command = new MySqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Email", email);
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Student student = new Student()
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Email = reader.GetString(2),
                        PhoneNo = reader.GetString(3),
                        Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        BatchId = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                        IsDeleted = reader.IsDBNull(6) ? false : reader.GetBoolean(6)
                    };
                    return student; 
                }
                return null;
            }
        }
    }
}

        public ICollection<Student> GetStudents()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Student> students = new List<Student>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Student\GetStudents.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Student student = new Student()
                    {
                        Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            PhoneNo = reader.GetString(3),
                            Address = reader.GetString(3),
                            BatchId = reader.GetInt32(5),
                            IsDeleted = reader.GetBoolean(6)
                    };
                    students.Add(student);
                }
                return students;
            }
        }

        public bool IsExist(string email)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Student\GetStudent.sql");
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