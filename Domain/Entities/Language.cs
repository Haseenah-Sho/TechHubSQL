using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Domain.Entities
{
    public class Language : BaseEntity
    {
        public string Name {get; set;} = default!;
    }
}