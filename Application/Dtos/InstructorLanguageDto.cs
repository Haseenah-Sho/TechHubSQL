using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class InstructorLanguageDto
    {
        public int Id {get; set;}
        public bool IsDeleted {get; set;} = false;
        public DateTime DateCreated {get; set;} = DateTime.UtcNow;
        public int InstructorId {get; set;}
        public int LanguageId {get; set;}
    }
}