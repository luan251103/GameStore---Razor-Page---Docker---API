using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.DAOs;
using Models.Models;
using Repository.Interfaces;

namespace Repository.Repositories
{
    public class CheckprofileGameRepository : ICheckProfileGameRepository
    {
        private CheckProfileGameDAO _checkProfileGameDAO;
        public CheckprofileGameRepository(CheckProfileGameDAO checkProfileGameDAO)
        {
            _checkProfileGameDAO = checkProfileGameDAO;
        }
        public async Task<bool> GetCheckLibrary(string username, string Gid) => await _checkProfileGameDAO.GetCheckLibrary(username, Gid);
        public async Task<Profile> GetProfileByUsername(string id) => await _checkProfileGameDAO.GetProfileByUsername(id);
        public async Task<IEnumerable<Game>> GetUserLibrary(Profile item) => await _checkProfileGameDAO.GetUserLibrary(item);
        public async Task<IEnumerable<Profile>> GetUserByType(string type) => await _checkProfileGameDAO.GetUserByType(type);


    }
}
