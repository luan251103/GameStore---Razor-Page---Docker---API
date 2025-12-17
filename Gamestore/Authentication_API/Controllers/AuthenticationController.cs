using Authentication_API.Models;
using BussinessLogic.Interfaces;
using BussinessLogic.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;

namespace Authentication_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        [HttpGet("Login")]
        public async Task<Profile> Login(string username, string password) => await _authenticationService.Login(username, password);
        [HttpPost("Register")]
        public async Task<bool> Register([FromBody] RegisterGoogleRequest request) 
            => await _authenticationService.Register(request.Username, request.Password, request.Email, request.Type);
        [HttpPost("RegisterGoogle")]
        public async Task<bool> RegisterGoogle([FromBody] RegisterGoogleRequest request)
        {
            return await _authenticationService.RegisterGoogle(request.Username, request.Password, request.Email, request.Type);
        }
        [HttpGet("LoginAdmin")]
        public async Task<Profile> LoginAdmin(string username, string password) => await _authenticationService.LoginAdmin(username, password);
        [HttpPut("ResendOTP")]

        public async Task<Boolean> ResendOTP([FromBody] Email email) => await _authenticationService.ResendOTP(email.email);
        [HttpGet("GetByEmail")]

        public async Task<Profile> GetByEmail(string email)  => await _authenticationService.GetByEmail(email);
        [HttpGet("GetByUsername")]

        public async Task<Profile> GetByUsername(string username) => await _authenticationService.GetByUsername(username);
        [HttpPut("ConfirmGoogle")]

        public async Task<Boolean> ConfirmGoogle([FromBody] Email email) => await _authenticationService.ConfirmGoogle(email.email);
        [HttpGet("SendOTP")]

        public async Task SendOTP(string Email) => await _authenticationService.SendOTP(Email);
        [HttpPut("CheckOTP")]

        public async Task<bool> CheckOTP([FromBody] CheckOTP checkOTP) => await _authenticationService.CheckOTP(checkOTP.email, checkOTP.code, checkOTP.type);
        [HttpPut("ChangePassword")]

        public async Task<bool> ChangePassword([FromBody] ChangePassword changePassword) => await _authenticationService.ChangePassword(changePassword.username, changePassword.password);

    }
}
