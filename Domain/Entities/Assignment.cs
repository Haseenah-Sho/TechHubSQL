using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Domain.Entities
{
    public class Assignment : BaseEntity
    {
        public int InstructorId {get; set;}
        public int BatchId {get; set;}
        public  string QuestionStoragePath {get; set;} = default!;
        public DateTime SubmissionDate {get; set;}
    }
}