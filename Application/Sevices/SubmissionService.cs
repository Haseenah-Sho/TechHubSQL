using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Repositories;

namespace TechHubSql.Application.Sevices
{
    public class SubmissionService : ISubmissionService
    {
        ISubmissionRepository submissionRepository = new SubmissionRepository();
        IUserRepository userRepository = new UserRepository();
        IStudentRepository studentRepository = new StudentRepository();
        public SubmissionResponseModel CreateSubmission(SubmissionRequestModel submissionRequest)
        {
            var submission = submissionRepository.CheckSubmission(submissionRequest.AssignmentId);
            if (submission == null) return null;
            var email = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(email);
            Submission submission1 = new Submission
            {
                AssignmentId = submissionRequest.AssignmentId,
                SolutionStoragePath = submissionRequest.SolutionStoragePath,
                StudentId = student.Id,
            };
            submissionRepository.AddToDb(submission1);
            SubmissionResponseModel submissionResponse = new SubmissionResponseModel(submission1.AssignmentId, submission1.SolutionStoragePath, submission1.Score, submission1.Feedback);

            return submissionResponse;
        }


        public ICollection<SubmissionDto> GetSubmissions()
        {
            ICollection<SubmissionDto> submissions = new List<SubmissionDto>();
            var listOfSubmissions = submissionRepository.GetSubmissions();
            foreach (var item in listOfSubmissions)
            {
                var submission = new SubmissionDto
                {
                    Id = item.Id,
                    AssignmentId = item.AssignmentId,
                    SolutionStoragePath = item.SolutionStoragePath,
                    Score = item.Score,
                    Feedback = item.Feedback
                };
                submissions.Add(submission);
            }
            return submissions;
        }


        public SubmissionResponseModel? GetSubmissionById(int id)
        {
            var response = submissionRepository.GetSubmission(id);
            if (response == null) return null;
            return new SubmissionResponseModel(response.AssignmentId, response.SolutionStoragePath, response.Score, response.Feedback);
        }

        public ICollection<Submission> GetSubmissions(int assignmentId)
        {
            ICollection<Submission> submissions = new List<Submission>();
            foreach (var item in submissionRepository.GetSubmissions())
            {
                if (item.AssignmentId == assignmentId)
                {
                    submissions.Add(item);
                }
            }
            return submissions;
        }

        public UpdateSubmissionResponseModel? Update(int assignmentId, UpdateSubmissionRequestModel model)
        {
            var submission = submissionRepository.GetSubmission(assignmentId);
            if (submission == null) return null;

            submission.Score = model.Score;
            submission.Feedback = model.Feedback;

            submissionRepository.Update(submission);

            return new UpdateSubmissionResponseModel(
                submission.Id,
                submission.Score,
                submission.Feedback
            );
        }

    }
}