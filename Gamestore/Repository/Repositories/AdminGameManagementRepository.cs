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
    public class AdminGameManagementRepository : IAdminGameManagementRepocitory
    {
        private AdminGameManagementDAO _DAO;

        public AdminGameManagementRepository(AdminGameManagementDAO adminGameManagementDAO)
        {
            _DAO = adminGameManagementDAO;
        }

        public async Task Delete(string id) => await _DAO.Delete(id);

        public async Task<Game> GetById(string id) => await _DAO.GetById(id);

        public async Task<IEnumerable<Game>> GetGameDelete() => await _DAO.GetGameDelete();

        public async Task<IEnumerable<Game>> GetGamesByGameName(string name) => await _DAO.GetGamesByGameName(name);

        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName) => await _DAO.GetGamesBySellerName(sellerName);

        public async Task<IEnumerable<Game>> GetListAll() => await _DAO.GetListAll();

        public async Task<IEnumerable<Game>> GetNewGameList() => await _DAO.GetNewGameList();

        public async Task<IEnumerable<Game>> GetTopSaleGameList() => await _DAO.GetTopSaleGameList();

        public async Task<IEnumerable<Game>> searchGameByCategory(string id) => await _DAO.searchGameByCategory(id);

        public async Task Update(string gameId, string status) => await _DAO.Update(gameId, status);
    }
}
