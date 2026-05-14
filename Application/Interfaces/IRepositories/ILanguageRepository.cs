using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface ILanguageRepository
    {
        void AddToDb(Language language);
        ICollection<Language>? GetLanguages();
        bool CheckLanguage(string name);
        Language? GetLanguage(string name);
    }
}