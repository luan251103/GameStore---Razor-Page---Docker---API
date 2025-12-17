using DataAccess.DAOs;
using Models.Models;
using Models.ViewModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class InformationProfileRespository : IInformationProfileRepository
    {
        private InformationProfileDAO _informationProfileDAO;
        public InformationProfileRespository(InformationProfileDAO informationProfileDAO)
        {
            _informationProfileDAO = informationProfileDAO;
        }
        public async Task<Profile> GetByUsername(string username) => await _informationProfileDAO.GetByUsername(username);
        public async Task<IEnumerable<Purchase>> GetCountLibrary(string username) => await _informationProfileDAO.GetCountLibrary(username); 
        public async Task<bool> ChangePassword(string username, string password) => await _informationProfileDAO.ChangePassword(username, password);
        public async Task<Boolean> ChangeInformation(string username, string fullname, string gender, DateTime? birthDate) => await _informationProfileDAO.ChangeInformation(username, fullname, gender, birthDate);
    }
}
