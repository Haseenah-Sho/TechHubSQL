using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface ISubmissionRepository
    {
        void AddToDb(Submission submission);
        bool CheckSubmission(int assignmentId);
        ICollection<Submission> GetSubmissions();
        void Update(Submission submission);
        Submission? GetSubmission(int assignmentId);
    }
}