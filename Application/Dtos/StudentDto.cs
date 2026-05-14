using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class StudentDto
    {
        public int Id {get; set;}
        public bool IsDeleted {get; set;} = false;
        public DateTime DateCreated {get; set;} = DateTime.UtcNow;
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;
         public string Name {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public string Address {get; set;} = default!;
        public int BatchId{get; set;}
        public int GuardianId{get; set;}
    }

    public record RegisterStudentRequestModel(string Email, string Password, string Name, string PhoneNo, string Address);
    public record RegisterStudentResponseModel(string Name);
}