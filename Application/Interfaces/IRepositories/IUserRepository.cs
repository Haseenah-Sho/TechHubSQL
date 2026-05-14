using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        void AddToDb(User user);
        bool IsExist(string email);
        User? GetUser(string email);
        void AddCurrentUserToDb(string email);
        string GetCurrentUser();
    }
}