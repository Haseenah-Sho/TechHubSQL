using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IInstructorRepository
    {
        void AddToDb(Instructor instructor);
        bool CheckEmail(string email);
        Instructor? GetInstructor(string email);
        ICollection<Instructor>? GetInstructors();
    }
}