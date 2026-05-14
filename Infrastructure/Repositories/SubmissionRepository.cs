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
    public class SubmissionRepository : ISubmissionRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Submission submission)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Submission\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"StudentId", submission.StudentId);
                    command.Parameters.AddWithValue(@"AssignmentId", submission.AssignmentId);
                    command.Parameters.AddWithValue(@"SolutionStoragePath", submission.SolutionStoragePath);
                    command.Parameters.AddWithValue(@"Score", submission.Score);
                    command.Parameters.AddWithValue(@"Feedback", submission.Feedback);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool CheckSubmission(int assignmentId)
        {
            using (var connection = context.CreateConnection())
            {
                connection.Open();
                var query = File.ReadAllText(@"Querries\Submission\GetSubmission.sql");

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AssignmentId", assignmentId);

                    using (var reader = command.ExecuteReader())
                    {
                        return reader.Read();
                    }
                }
            }
        }

        public Submission? GetSubmission(int assignmentId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Submission\GetSubmission.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AssignmentId", assignmentId);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        Submission submission = new Submission()
                        {
                            Id = reader.GetInt32(0),
                            StudentId = reader.GetInt32(1),
                            AssignmentId = reader.GetInt32(2),
                            SolutionStoragePath = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Score = reader.IsDBNull(4) ? 0 : reader.GetDouble(4),
                            Feedback = reader.IsDBNull(5) ? null : reader.GetString(5),
                            IsDeleted = reader.IsDBNull(6) ? false : reader.GetBoolean(6)
                        };
                        return submission;
                    }
                    return null;
                }
            }
        }

        public ICollection<Submission> GetSubmissions()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Submission> submissions = new List<Submission>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Submission\GetSubmissions.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Submission submission = new Submission()
                    {
                        Id = reader.GetInt32(0),
                        StudentId = reader.GetInt32(1),
                        AssignmentId = reader.GetInt32(2),
                        SolutionStoragePath = reader.GetString(3),
                        Score = reader.GetDouble(4),
                        Feedback = reader.GetString(5),
                        IsDeleted = reader.IsDBNull(6) ? false : reader.GetBoolean(6)
                    };
                    submissions.Add(submission);
                }
                return submissions;
            }
        }

        public void Update(Submission submission)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Submission\UpdateSubmission.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Score", submission.Score);
                    command.Parameters.AddWithValue(@"Feedback", submission.Feedback);
                    command.Parameters.AddWithValue("@SubmissionId", submission.Id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}