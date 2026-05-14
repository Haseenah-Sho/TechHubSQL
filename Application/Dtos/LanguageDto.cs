using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class LanguageDto
    {
        public int Id {get; set;}
        public bool IsDeleted {get; set;} = false;
        public DateTime DateCreated {get; set;} = DateTime.UtcNow;
        public string Name {get; set;} = default!;
    }

    public record CreateLanguageRequestModel(string Name);
    public record CreateLanguageResponseModel(string Name);
}