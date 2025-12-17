using BussinessLogic.Interfaces;
using Models.Models;
using Models.ViewModel;
using Repository.Interfaces;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class InformationProfileService : IInformationProfileService
    {
        private readonly IInformationProfileRepository _informationProfileRepository;
        public InformationProfileService(IInformationProfileRepository informationProfileRepository)
        {
            _informationProfileRepository = informationProfileRepository;
        }
        public async Task<Profile> GetByUsername(string username) => await _informationProfileRepository.GetByUsername(username);
        public async Task<IEnumerable<Purchase>> GetCountLibrary(string username) => await _informationProfileRepository.GetCountLibrary(username);
        public async Task<bool> ChangePassword(string username, string password) => await _informationProfileRepository.ChangePassword(username, password);
        public async Task<Boolean> ChangeInformation(string username, string fullname, string gender, DateTime? birthDate) => await _informationProfileRepository.ChangeInformation(username, fullname, gender, birthDate);
    }
}
