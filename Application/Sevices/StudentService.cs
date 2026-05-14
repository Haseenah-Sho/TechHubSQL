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
    public class StudentService : IStudentService
    {
        IStudentRepository studentRepository = new StudentRepository();
        IUserRepository userRepository = new UserRepository();
        public RegisterStudentResponseModel? Register(RegisterStudentRequestModel registerStudentRequest)
        {
            var studentExist = userRepository.IsExist(registerStudentRequest.Email);
            if (studentExist) return null;
            User user = new User
            {
                Email = registerStudentRequest.Email,
                Password = registerStudentRequest.Password,
                Role = "app_Student"
            };
            userRepository.AddToDb(user);
            Student student = new Student
            {
                Email = registerStudentRequest.Email,
                Name = registerStudentRequest.Name,
                PhoneNo = registerStudentRequest.PhoneNo,
                Address = registerStudentRequest.Address,
                BatchId = 1
            };
            studentRepository.AddToDb(student);
            RegisterStudentResponseModel registerStudent = new RegisterStudentResponseModel(student.Name);
            return registerStudent;
        }
    } 
}