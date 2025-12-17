using BussinessLogic.Interfaces;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthenticationRepository _authenticationRepository;
        public AuthenticationService(IAuthenticationRepository authenticationRepository)
        {
            _authenticationRepository = authenticationRepository;
        }
        public async Task<Profile> GetByUsername(string username) => await _authenticationRepository.GetByUsername(username);

        public async Task<Profile> Login(string username, string password)
        {
            return await _authenticationRepository.Login(username, password);
        }
        public async Task<bool> Register(string username, string password, string email, string type)
        {
            return await _authenticationRepository.Register(username, password, email, type);
        }
        public async Task<bool> RegisterGoogle(string username, string password, string email, string type) => await _authenticationRepository.RegisterGoogle(username, password, email, type);
        public async Task<Profile> LoginAdmin(string username, string password) => await _authenticationRepository.LoginAdmin(username, password);
        public async Task<Boolean> ResendOTP(string email) => await _authenticationRepository.ResendOTP(email);
        public async Task<Profile> GetByEmail(string email)
        {
            return await _authenticationRepository.GetByEmail(email);
        }
        public async Task<Boolean> ConfirmGoogle(string email) => await _authenticationRepository.ConfirmGoogle(email);
        public async Task SendOTP(string Email) => await _authenticationRepository.SendOTP(Email);
        public async Task<bool> CheckOTP(string email, string otp, string type) => await _authenticationRepository.CheckOTP(email, otp, type);
        public async Task<bool> ChangePassword(string username, string password) => await _authenticationRepository.ChangePassword(username, password);

    }
}
