using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IAssignmentRepository
    {
        void AddToDb(Assignment assignment);
        bool CheckAssignment(int batchId);
        Assignment? GetAssignment(int batchId);
        ICollection<Assignment> GetAssignments();
    }
}