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
    public class GameRepository : IGameRepository
    {
        private GameDAO _gameDAO;

        public GameRepository(GameDAO gameDAO)
        {
            _gameDAO = gameDAO;
        }
        public async Task<IEnumerable<Feedback>> GetAllFeedbackByGID(string gid) => await _gameDAO.GetAllFeedbackByGID(gid);
        public async Task<IEnumerable<Category>> GetCategoriesByGameId(string id) => await _gameDAO.GetCategoriesByGameId(id);
        public async Task<IEnumerable<Game>> GetListAll() => await _gameDAO.GetListAll();
        public async Task<IEnumerable<Game>> GetNewGameList() => await _gameDAO.GetNewGameList();
        public async Task<IEnumerable<Game>> GetTopSaleGameList() => await _gameDAO.GetTopSaleGameList();
        public async Task<Game> GetGameById(string id) => await _gameDAO.GetGameById(id);
        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName) => await _gameDAO.GetGamesBySellerName(sellerName);
        public async Task<IEnumerable<Game>> GetGamesByGameName(string name) => await _gameDAO.GetGamesByGameName(name);
        public async Task<IEnumerable<Game>> searchGameByCategory(string id) => await _gameDAO.searchGameByCategory(id);
        public async Task AddCard(string gid, string uid) => await _gameDAO.AddCard(gid, uid);
        public async Task<IEnumerable<Game>> GetCard(string uid) => await _gameDAO.GetCard(uid);
        public async Task DeleteCard(string gid, string uid) => await _gameDAO.DeleteCard(gid, uid);
        public async Task<bool> CheckCart(string uid, string gid) => await _gameDAO.CheckCart(uid, gid);
    }
}
