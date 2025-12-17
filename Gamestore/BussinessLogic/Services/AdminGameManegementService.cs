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
    public class AdminGameManegementService : IAdminGameManegementService
    {

        private readonly IAdminGameManagementRepocitory _repo;
       
        public AdminGameManegementService(IAdminGameManagementRepocitory item)
        {
            _repo = item;
        }

        public async Task DeleteGame(string id)
        {
            // Thêm logic nghiệp vụ nếu cần
            await _repo.Delete(id);
        }

        public async Task<IEnumerable<Game>> GetGameAfterDelete() => await _repo.GetGameDelete();

        public async Task<Game> GetGameById(string id)
        {
            return await _repo.GetById(id);
        }

        public async Task<IEnumerable<Game>> GetGamesByGameName(string name)
        {
            return await _repo.GetGamesByGameName(name);
        }

        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName)
        {
            return await _repo.GetGamesBySellerName(sellerName);
        }

        public async Task<IEnumerable<Game>> GetListAllGame()
        {
            return await _repo.GetListAll();
        }

        public async Task<IEnumerable<Game>> GetNewGameList()
        {
            return await _repo.GetNewGameList();
        }

        public async Task<IEnumerable<Game>> GetTopSaleGameList()
        {
            return await _repo.GetTopSaleGameList();
        }

        public async Task<IEnumerable<Game>> searchGameByCategory(string id)
        {
            return await _repo.searchGameByCategory(id);
        }

        public async Task UpdateGame(string gameId, string status)
        {
             await _repo.Update(gameId,status);
        }
    }
}
