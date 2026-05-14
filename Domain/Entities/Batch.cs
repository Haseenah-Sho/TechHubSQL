using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Domain.Entities
{
    public class Batch : BaseEntity
    {
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;
    }
}