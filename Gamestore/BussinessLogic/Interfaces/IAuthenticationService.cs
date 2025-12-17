using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IAuthenticationService
    {
        Task<Profile> GetByUsername(string username);
        Task<Profile> Login(string username, string password);
        Task<bool> Register(string username, string password, string email, string type);
        Task<bool> RegisterGoogle(string username, string password, string email, string type);
        Task<Profile> LoginAdmin(string username, string password);
        Task<Boolean> ResendOTP(string email);
        Task<Profile> GetByEmail(string email);
        Task<Boolean> ConfirmGoogle(string email);
        Task SendOTP(string Email);
        Task<bool> CheckOTP(string email, string otp, string type);
        Task<bool> ChangePassword(string username, string password);
    }
}
