using BussinessLogic.Interfaces;
using InformationProfile_API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using Models.ViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InformationProfile_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InformationProfileController : ControllerBase
    {
        private readonly IInformationProfileService _informationProfileService;
        public InformationProfileController(IInformationProfileService informationProfileService)
        {
            _informationProfileService = informationProfileService;
        }

        [HttpGet("GetByUsername")]

        public async Task<Profile> GetByUsername(string username) => await _informationProfileService.GetByUsername(username);
        [HttpPut("ChangePassword")]

        public async Task<bool> ChangePassword([FromBody] ChangePassword changePassword) => await _informationProfileService.ChangePassword(changePassword.username, changePassword.password);
        [HttpGet("GetCountLibrary")]

        public async Task<IEnumerable<Purchase>> GetCountLibrary(string username) => await _informationProfileService.GetCountLibrary(username);
        [HttpPut("ChangeInformation")]

        public async Task<bool> ChangeInformation([FromBody] ChangeInformation changeInformation) => await _informationProfileService.ChangeInformation(changeInformation.username, changeInformation.fullname, changeInformation.gender, changeInformation.birthDate);


    }
}
