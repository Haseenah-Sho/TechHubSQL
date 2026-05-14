using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IStudentRepository
    {
        void AddToDb(Student student);
        Student? GetStudent(string email);
        bool IsExist(string email);
        ICollection<Student> GetStudents();
    }
}