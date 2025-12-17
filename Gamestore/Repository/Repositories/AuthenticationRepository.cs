using DataAccess.DAOs;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private AuthenticationDAO _authenticationDAO;
        public AuthenticationRepository(AuthenticationDAO authentication)
        {
            _authenticationDAO = authentication;
        }
        public async Task<Profile> GetByUsername(string username) => await _authenticationDAO.GetByUsername(username);

        public async Task<Profile> Login(string username, string password)
        {
            return await _authenticationDAO.Login(username, password);
        }
        public async Task<bool> Register(string username, string password, string email, string type)
        {
            return await _authenticationDAO.Register(username, password, email, type);
        }
        public async Task<bool> RegisterGoogle(string username, string password, string email, string type) => await _authenticationDAO.RegisterGoogle(username, password, email, type);
        public async Task<Profile> LoginAdmin(string username, string password) => await _authenticationDAO.LoginAdmin(username, password);
        public async Task<Boolean> ResendOTP(string email) => await _authenticationDAO.ResendOTP(email);
        public async Task<Profile> GetByEmail(string email) => await _authenticationDAO.GetByEmail(email);
        public async Task<Boolean> ConfirmGoogle(string email) => await _authenticationDAO.ConfirmGoogle(email);
        public async Task SendOTP(string Email) => await _authenticationDAO.SendOTP(Email);
        public async Task<bool> CheckOTP(string email, string otp, string type) => await _authenticationDAO.CheckOTP(email, otp, type);

        public async Task<bool> ChangePassword(string username, string password) => await _authenticationDAO.ChangePassword(username, password);



    }
}
