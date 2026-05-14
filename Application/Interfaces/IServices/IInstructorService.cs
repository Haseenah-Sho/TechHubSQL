using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface IInstructorService
    {
        RegisterInstructorResponseModel? Register(RegisterInstructorRequestModel instructorRequestModel);
        InstructorDto? GetInstructor(string email);
        ICollection<InstructorDto> GetInstructors();
    }
}