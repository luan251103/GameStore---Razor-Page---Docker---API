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
    public class SellerRepository : ISellerRepository
    {
        private SellerDAO _DAO;
        public SellerRepository(SellerDAO item)
        {
            _DAO = item;
        }

        public async Task<IEnumerable<Category>> GetAllCate() => await _DAO.GetAllCate();
        public async Task<Game> GetGameDetails(string id) => await _DAO.GetGameDetails(id);
        public async Task<List<Category>> GetCategoriesOfThisGame(string item) => await _DAO.GetCategoriesOfThisGame(item);
        public async Task AddGame(Game item, List<string> item2) => await _DAO.AddGame(item, item2);
        public async Task UpdateGame(Game item, List<string> item2) => await _DAO.UpdateGame(item, item2);
        public async Task DeleteGame(string id) => await _DAO.DeleteGame(id);
        public async Task<IEnumerable<Game>> GetMyGames(string sellername) => await _DAO.GetMyGames(sellername);
    }
}
