using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class GuardianDto
    {
        public int Id {get; set;}
        public bool IsDeleted {get; set;} = false;
        public DateTime DateCreated {get; set;} = DateTime.UtcNow;
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;
        public string Name {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
    }

    public record RegisterGuardianRequestModel(string Email, string Password, string Name, string PhoneNo);
    public record RegisterGuardianResponseModel(string Name);
}