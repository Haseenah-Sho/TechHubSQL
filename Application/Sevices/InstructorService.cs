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
    public class InstructorService : IInstructorService
    {
        IInstructorRepository instructorRepository = new InstructorRepository();
        IUserRepository userRepository = new UserRepository();
        public InstructorDto? GetInstructor(string email)
        {
            var response = instructorRepository.GetInstructor(email);
            if (response == null) return null;
            return new InstructorDto
            {
                Id = response.Id,
                Name = response.Name,
                Email = response.Email,
                PhoneNo = response.PhoneNo
            };
        }

        public ICollection<InstructorDto> GetInstructors()
        {
            ICollection<InstructorDto> instructors = new List<InstructorDto>();
            var listOfInstructors = instructorRepository.GetInstructors();
            foreach (var item in listOfInstructors)
            {
                var instructor = new InstructorDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    Email = item.Email,
                    PhoneNo = item.PhoneNo
                };
                instructors.Add(instructor);
            }
            return instructors;
        }

        public RegisterInstructorResponseModel? Register(RegisterInstructorRequestModel instructorRequestModel)
        {
            var instructorExist = userRepository.IsExist(instructorRequestModel.Email);
            if (instructorExist) return null;
            User user = new User
            {
                Email = instructorRequestModel.Email,
                Password = instructorRequestModel.Password,
                Role = "Instructor"
            };
            userRepository.AddToDb(user);
            Instructor instructor = new Instructor
            {
                Email = instructorRequestModel.Email,
                Name = instructorRequestModel.Name,
                PhoneNo = instructorRequestModel.PhoneNo
            };
            instructorRepository.AddToDb(instructor);
            RegisterInstructorResponseModel responseModel = new RegisterInstructorResponseModel(instructor.Name);
            return responseModel;
        }
    }
}