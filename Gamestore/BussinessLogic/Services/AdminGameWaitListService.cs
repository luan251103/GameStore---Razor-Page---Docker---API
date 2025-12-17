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
    public class AdminGameWaitListService : IAdminGameWaitListService
    {
        private readonly IAdminGameWaitListRepository _repository;
        
        public AdminGameWaitListService(IAdminGameWaitListRepository repository)
        {
            _repository = repository;
        }



        public async Task<Game> ApproveGame(string username) => await _repository.ApproveGame(username);
        public async Task<IEnumerable<Game>> GetGameApproveAll() => await _repository.GetGameApproveAll();

        public async Task<IEnumerable<Game>> GetListAllGame()
        {
            return await _repository.GetListAll();
        }
    }
}
