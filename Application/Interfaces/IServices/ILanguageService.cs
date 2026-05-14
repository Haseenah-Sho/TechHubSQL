using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface ILanguageService
    {
        CreateLanguageResponseModel? Create(CreateLanguageRequestModel model);
        Language? GetLanguage(string name);
        ICollection<Language?> GetLanguages();
    }
}