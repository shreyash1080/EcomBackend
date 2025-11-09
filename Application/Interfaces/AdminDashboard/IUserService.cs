using Application.Models;
using Common.Response;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.AdminDashboard
{
    public interface IUserService
    {
        Task<ServiceResponse<ResponseUserModel>> AddUsersServiceAsync(UserModel user);
        Task<string> GetUserLoginServiceAsync(string email, string password);

    }
}
