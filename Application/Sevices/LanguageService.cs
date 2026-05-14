using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Repositories;

namespace TechHubSql.Application.Sevices
{
    public class LanguageService : ILanguageService
    {
        ILanguageRepository languageRepository = new LanguageRepository();
        public CreateLanguageResponseModel? Create(CreateLanguageRequestModel model)
        {
            var languageExist = languageRepository.CheckLanguage(model.Name);
            if (languageExist == null) return null;
            Language language = new Language
            {
                Name = model.Name
            };
            languageRepository.AddToDb(language);
            CreateLanguageResponseModel responseModel = new CreateLanguageResponseModel(language.Name)
            {
                Name = language.Name
            };
            return responseModel;
        }

        public Language? GetLanguage(string name)
        {
            return languageRepository.GetLanguage(name);
        }
        public ICollection<Language?> GetLanguages()
        {
            return languageRepository.GetLanguages().ToList();
        }
    }
}