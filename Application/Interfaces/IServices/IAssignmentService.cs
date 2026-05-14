using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface IAssignmentService
    {
        AssignmentResponseModel? CreateAssignment(AssignmentRequestModel requestModel);
        ICollection<AssignmentDto> GetAssignments();
        AssignmentResponseModel? GetAssignment(int batchId);
        ICollection<Assignment> GetAssignmentsByBatchId();
        ICollection<Assignment> GetAssignmentsByInstructorId();
    }
}