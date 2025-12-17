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
    public class CheckProfileGameService : ICheckProfileGameService
    {
        private readonly ICheckProfileGameRepository _checkProfileGameRepository;

        public CheckProfileGameService(ICheckProfileGameRepository checkProfileGameRepository)
        {
            _checkProfileGameRepository = checkProfileGameRepository;
        }

        public async Task<bool> GetCheckLibrary(string username, string Gid)
        {
            return await _checkProfileGameRepository.GetCheckLibrary(username, Gid);
        }

        public async Task<Profile> GetProfileByUsername(string id)
        {
            return await _checkProfileGameRepository.GetProfileByUsername(id);
        }

        public async Task<IEnumerable<Game>> GetUserLibrary(Profile item) => await _checkProfileGameRepository.GetUserLibrary(item);

        public async Task<IEnumerable<Profile>> GetUserByType(string type)
        {
            return await _checkProfileGameRepository.GetUserByType(type);
        }
    }
}
