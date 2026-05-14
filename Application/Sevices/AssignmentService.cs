using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Context;
using TechHubSql.Infrastructure.Repositories;

namespace TechHubSql.Application.Sevices
{
    public class AssignmentService : IAssignmentService
    {
        IAssignmentRepository assignmentRepository = new AssignmentRepository();
        IStudentRepository studentRepository = new StudentRepository();
        IInstructorRepository instructorRepository = new InstructorRepository();
        IUserRepository userRepository = new UserRepository();
        
        public AssignmentResponseModel? CreateAssignment(AssignmentRequestModel requestModel)
        {
            var email = userRepository.GetCurrentUser();
            var instructor = instructorRepository.GetInstructor(email);
            Assignment assignment = new Assignment
            {
                BatchId = requestModel.BatchId,
                QuestionStoragePath = requestModel.QuestionStoragePath,
                SubmissionDate = requestModel.SubmissionDate,
                InstructorId = instructor.Id
            };
            assignmentRepository.AddToDb(assignment);
            AssignmentResponseModel assignmentResponse = new AssignmentResponseModel(assignment.InstructorId, assignment.BatchId, assignment.QuestionStoragePath, assignment.SubmissionDate);
            return assignmentResponse;
        }
        
        public AssignmentResponseModel? GetAssignment(int id)
        {
            var response = assignmentRepository.GetAssignment(id);
            if (response == null) return null;
            return new AssignmentResponseModel(response.InstructorId, response.BatchId, response.QuestionStoragePath, response.SubmissionDate);
        }
        

        public ICollection<AssignmentDto> GetAssignments()
        {
            ICollection<AssignmentDto> assignments = new List<AssignmentDto>();
            var listOfAssignments = assignmentRepository.GetAssignments();
            foreach (var item in listOfAssignments)
            {
                var assignment = new AssignmentDto
                {
                    Id = item.Id,
                    InstructorId = item.InstructorId,
                    BatchId = item.BatchId,
                    QuestionStoragePath = item.QuestionStoragePath,
                    SubmissionDate = item.SubmissionDate
                };
                assignments.Add(assignment);
            }
            return assignments;
        }

        public ICollection<Assignment> GetAssignmentsByBatchId()
        {
            var email = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(email);
            ICollection<Assignment> assignments = new List<Assignment>();
            foreach (var item in assignmentRepository.GetAssignments())
            {
                if(item.BatchId == student.BatchId)
                {
                    assignments.Add(item);
                }
            }
            return assignments;
        }
            
        public ICollection<Assignment> GetAssignmentsByInstructorId()
        {
            var email = userRepository.GetCurrentUser();
            var instructor = instructorRepository.GetInstructor(email);
            ICollection<Assignment> assignments = new List<Assignment>();
            foreach (var item in assignmentRepository.GetAssignments())
            {
                if(item.BatchId == instructor.Id)
                {
                    assignments.Add(item);
                }
            }
            return assignments;
        }
    }
}