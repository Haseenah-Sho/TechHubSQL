using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Domain.Entities
{
    public class Submission : BaseEntity
    {
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public  string SolutionStoragePath {get; set;} = default!;
        public double Score {get; set;}
        public string Feedback {get; set;} = default!;
    }
}