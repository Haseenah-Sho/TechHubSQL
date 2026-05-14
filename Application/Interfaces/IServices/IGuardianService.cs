using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface IGuardianService
    {
        RegisterGuardianResponseModel? Register(RegisterGuardianRequestModel guardianRequestModel);
    }
}