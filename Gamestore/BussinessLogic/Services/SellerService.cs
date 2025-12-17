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
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _repo;

        public SellerService(ISellerRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Category>> GetAllCate() => await _repo.GetAllCate();
        public async Task<Game> GetGameDetails(string id) => await _repo.GetGameDetails(id);
        public async Task<List<Category>> GetCategoriesOfThisGame(string item) => await _repo.GetCategoriesOfThisGame(item);
        public async Task AddGame(Game item, List<string> item2) => await _repo.AddGame(item, item2);
        public async Task UpdateGame(Game item, List<string> item2) => await _repo.UpdateGame(item, item2);
        public async Task DeleteGame(string id) => await _repo.DeleteGame(id);
        public async Task<IEnumerable<Game>> GetMyGames(string sellername) => await _repo.GetMyGames(sellername);
    }
}
