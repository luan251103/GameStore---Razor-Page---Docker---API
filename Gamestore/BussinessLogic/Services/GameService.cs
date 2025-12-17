using BussinessLogic.Interfaces;
using Models.Models;
using Repository.Interfaces;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepo;
        private readonly IProfileRepository _profileRepository;
        public GameService(IGameRepository gameRepo, IProfileRepository profileRepository)
        {
            _gameRepo = gameRepo;
            _profileRepository = profileRepository;
        }

        public async Task<IEnumerable<Feedback>> GetAllFeedbackByGID(string gid) => await _gameRepo.GetAllFeedbackByGID(gid);

        public async Task<IEnumerable<Category>> GetCategoriesByGameId(string id)
        {
            return await _gameRepo.GetCategoriesByGameId(id);
        }

        public async Task<IEnumerable<Game>> GetListAllGame()
        {
            return await _gameRepo.GetListAll();
        }

        public async Task<IEnumerable<Game>> GetNewGameList()
        {
            return await _gameRepo.GetNewGameList();
        }

        public async Task<IEnumerable<Game>> GetTopSaleGameList()
        {
            return await _gameRepo.GetTopSaleGameList();
        }

        public async Task<Game> GetGameById(string id)
        {
            return await _gameRepo.GetGameById(id);
        }

        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName)
        {
            return await _gameRepo.GetGamesBySellerName(sellerName);
        }

        public async Task<IEnumerable<Game>> GetGamesByGameName(string name)
        {
            return await _gameRepo.GetGamesByGameName(name);
        }
        public async Task<IEnumerable<Game>> searchGameByCategory(string id)
        {
            return await _gameRepo.searchGameByCategory(id);
        }
        public async Task AddCard(string gid, string uid)
        {
            var profile = await _profileRepository.GetById(uid);
            if (profile.GidsNavigation.Any(g => g.Gid == gid))
            {
                await _profileRepository.UpdateWishlist(profile, gid);
            }
            await _gameRepo.AddCard(gid, uid);
        }
        public async Task<IEnumerable<Game>> GetCard(string uid)
        {
            return await _gameRepo.GetCard(uid);
        }
        public async Task DeleteCard(string gid, string uid)
        {
            await _gameRepo.DeleteCard(gid, uid);
        }
        public async Task<bool> CheckCart(string uid, string gid)
        {
            return await _gameRepo.CheckCart(uid, gid);
        }
    }
}
