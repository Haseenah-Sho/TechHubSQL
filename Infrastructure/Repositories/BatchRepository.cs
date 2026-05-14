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
    public class BatchRepository : IBatchRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Batch batch)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Batch\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Name", batch.Name);
                    command.Parameters.AddWithValue(@"ResumptionDate", batch.ResumptionDate);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool CheckBatch(string name)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Batch\GetBatch.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return true;
                    }
                    return false;
                }
            }
        }

        public Batch? GetBatch(string name)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Batch\GetBatch.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return new Batch()
                        {
                           Id = reader.GetInt32(0),
                           Name = reader.GetString(1),
                           ResumptionDate = reader.GetDateTime(2),
                           IsDeleted = reader.GetBoolean(3)
                        };
                    }
                    return null;
                }
            }
        }

        public ICollection<Batch>? GetBatches()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Batch> batches = new List<Batch>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Batch\GetBatches.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Batch batch = new Batch()
                    {
                        Id = reader.GetInt32(0),
                           Name = reader.GetString(1),
                           ResumptionDate = reader.GetDateTime(2),
                           IsDeleted = reader.GetBoolean(3)
                    };
                    batches.Add(batch);
                }
                return batches;
            }
        }
    }
}