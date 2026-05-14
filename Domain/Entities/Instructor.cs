using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Domain.Entities
{
    public class Instructor : BaseEntity
    {
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int LanguageId{get; set;}
        
    }
}