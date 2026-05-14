using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IGuardianRepository
    {
        void AddToDb(Guardian guardian);
        bool CheckEmail(string email);
        Guardian? GetGuardian(string email);
        ICollection<Guardian>? GetGuardians();
    }
}