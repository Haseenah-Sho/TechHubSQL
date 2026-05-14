using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Org.BouncyCastle.Crypto.Generators;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Repositories;

namespace TechHubSql.Application.Sevices
{
    public class UserService : IUserService
    {
        IUserRepository userRepository = new UserRepository();
        public LoginResponseModel? Login(LoginRequestModel requestModel)
        {
            var emailExist = userRepository.GetUser(requestModel.Email);
            if (emailExist is null)
            {
                return null;
            }
            if (requestModel.Password != emailExist.Password)
            {
                return null;
            }
            userRepository.AddCurrentUserToDb(requestModel.Email);
            
            LoginResponseModel loginResponseModel = new LoginResponseModel(emailExist.Email, emailExist.Role);
            return loginResponseModel;
        }
    }
}