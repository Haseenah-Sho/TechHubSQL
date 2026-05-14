using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Application.Dtos
{
    public class UserDto
    {
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;
        public int Id {get; set;}
        public bool IsDeleted {get; set;} = false;
        public DateTime DateCreated {get; set;} = DateTime.UtcNow;
    }

    public record LoginRequestModel(string Email, string Password);
    public record LoginResponseModel(string Email, string Role);
}