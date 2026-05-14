using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface ISubmissionService
    {
        SubmissionResponseModel CreateSubmission(SubmissionRequestModel submissionRequest);
        ICollection<SubmissionDto> GetSubmissions();
        SubmissionResponseModel? GetSubmissionById(int id);
        ICollection<Submission> GetSubmissions(int assignmentId);
        UpdateSubmissionResponseModel? Update(int id, UpdateSubmissionRequestModel model);
    }
}