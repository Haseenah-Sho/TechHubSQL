using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class AssignmentDto
    {
        public int InstructorId {get; set;}
        public int BatchId {get; set;}
        public  string QuestionStoragePath {get; set;} = default!;
        public DateTime SubmissionDate {get; set;}
        public int Id {get; set;}
    }
    
    public record AssignmentRequestModel(int BatchId, string QuestionStoragePath, DateTime SubmissionDate);
    public record AssignmentResponseModel(int InstructorId, int BatchId, string QuestionStoragePath, DateTime SubmissionDate);
    
}