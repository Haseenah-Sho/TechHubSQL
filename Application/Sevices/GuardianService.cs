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
    public class GuardianService : IGuardianService
    {
        IGuardianRepository guardianRepository = new GuardianRepository();
        IUserRepository userRepository = new UserRepository();
        public RegisterGuardianResponseModel? Register(RegisterGuardianRequestModel guardianRequestModel)
        {
            var guardianExist = userRepository.IsExist(guardianRequestModel.Email);
            if (guardianExist) return null;
            User user = new User
            {
                Email = guardianRequestModel.Email,
                Password = guardianRequestModel.Password
            };
            userRepository.AddToDb(user);
            Guardian guardian = new Guardian
            {
                Email = guardianRequestModel.Email,
                Name = guardianRequestModel.Name,
                PhoneNo = guardianRequestModel.PhoneNo
            };
            guardianRepository.AddToDb(guardian);
            RegisterGuardianResponseModel registerGuardian = new RegisterGuardianResponseModel(guardian.Name);
            return registerGuardian;
        }
    }
}