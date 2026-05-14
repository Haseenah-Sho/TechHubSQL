using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class SubmissionDto
    {
        public int Id {get; set;}
        public int AssignmentId {get; set;}
        public  string SolutionStoragePath {get; set;} = default!;
        public double Score {get; set;}
        public string Feedback {get; set;} = default!;
    }

    public record SubmissionRequestModel(int AssignmentId, string SolutionStoragePath);
    public record SubmissionResponseModel(int AssignmentId, string SolutionStoragePath, double Score, string Feedback);
    public record UpdateSubmissionRequestModel(double Score, string Feedback);
    public record UpdateSubmissionResponseModel(int Id, double Score, string Feedback);
}