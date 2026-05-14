using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class InstructorDto
    {
        public int Id {get; set;}
        public string Email {get; set;} = default!;
        public string Name {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
    }

    public record RegisterInstructorRequestModel(string Email, string Password, string Name, string PhoneNo);
    public record RegisterInstructorResponseModel(string Name);
}