using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class BatchDto
    {
        public int Id {get; set;}
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;
    }

    public record BatchRequestModel(string Name, DateTime ResumptionDate);
    public record BatchResponseModel(int Id, string Name, DateTime ResumptionDate);
}