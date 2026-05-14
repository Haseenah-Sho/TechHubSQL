using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Context;

namespace TechHubSql.Infrastructure.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();

        public bool CheckAssignment(int batchId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                var query = File.ReadAllText(@"Querries\Assignment\GetAssignment.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId); 
                    using (var reader = command.ExecuteReader())
                    {
                        return reader.Read();
                    }
                }
            }
        }
        public void AddToDb(Assignment assignment)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Assignment\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"InstructorId", assignment.InstructorId);
                    command.Parameters.AddWithValue(@"BatchId", assignment.BatchId);
                    command.Parameters.AddWithValue(@"QuestionStoragePath", assignment.QuestionStoragePath);
                    command.Parameters.AddWithValue(@"SubmissionDate", assignment.SubmissionDate);
                    command.ExecuteNonQuery();
                }
            }
        }
        public Assignment? GetAssignment(int id)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Assignment\GetAssignment.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Assignment assignment = new Assignment
                            {
                                Id = reader.GetInt32(0),
                                InstructorId = reader.GetInt32(1),
                                BatchId = reader.GetInt32(2),
                                QuestionStoragePath = reader.GetString(3),
                                SubmissionDate = reader.GetDateTime(4),
                                IsDeleted = reader.IsDBNull(5) ? false : reader.GetBoolean(5)
                            };
                            return assignment;
                        }
                        return null;
                    }
                }
            }
        }

        public ICollection<Assignment> GetAssignments()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Assignment> assignments = new List<Assignment>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Assignment\GetAssignments.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Assignment assignment = new Assignment()
                            {
                                Id = reader.GetInt32(0),
                                InstructorId = reader.GetInt32(1),
                                BatchId = reader.GetInt32(2),
                                QuestionStoragePath = reader.GetString(3),
                                SubmissionDate = reader.GetDateTime(4),
                                IsDeleted = reader.IsDBNull(5) ? false : reader.GetBoolean(5)
                            };
                            assignments.Add(assignment);
                        }
                    }
                }
                return assignments;
            }
        }
    }
}