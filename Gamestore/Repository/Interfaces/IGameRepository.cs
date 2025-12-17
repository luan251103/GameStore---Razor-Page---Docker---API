using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IGameRepository
    {
        Task<IEnumerable<Feedback>> GetAllFeedbackByGID(string gid);
        Task<IEnumerable<Category>> GetCategoriesByGameId(string id);
        Task<IEnumerable<Game>> GetListAll();
        Task<IEnumerable<Game>> GetNewGameList();
        Task<IEnumerable<Game>> GetTopSaleGameList();
        Task<Game> GetGameById(string id);
        Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName);
        Task<IEnumerable<Game>> GetGamesByGameName(string name);
        Task<IEnumerable<Game>> searchGameByCategory(string id);
        Task AddCard(string gid, string uid);
        Task<IEnumerable<Game>> GetCard(string uid);
        Task DeleteCard(string gid, string uid);
        Task<bool> CheckCart(string uid, string gid);
    }
}
