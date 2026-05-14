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
    public class LanguageRepository : ILanguageRepository
    {
        AdoTechHubContext context = new AdoTechHubContext();
        public void AddToDb(Language language)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Language\AddToDb.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"Name", language.Name);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool CheckLanguage(string name)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Language\GetLanguage.sql");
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

        public Language? GetLanguage(string name)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                string query = File.ReadAllText(@"Querries\Language\GetLanguage.sql");
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        Language language = new Language()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            IsDeleted = reader.GetBoolean(2)
                        };
                    }
                    return null;
                }
            }
        }

        public ICollection<Language>? GetLanguages()
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                ICollection<Language> languages = new List<Language>();
                connection.Open();
                string query = File.ReadAllText(@"Querries\Language\GetLanguages.sql");
                MySqlCommand command = new MySqlCommand(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Language language = new Language()
                    {
                        Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            IsDeleted = reader.GetBoolean(2)
                    };
                    languages.Add(language);
                }
                return languages;
            }
        }
    }
}