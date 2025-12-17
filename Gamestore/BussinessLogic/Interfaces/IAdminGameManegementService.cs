using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IAdminGameManegementService
    {

        Task<IEnumerable<Game>> GetListAllGame();
        Task<IEnumerable<Game>> GetTopSaleGameList();
        Task<IEnumerable<Game>> GetNewGameList();
        Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName);
        Task<IEnumerable<Game>> GetGamesByGameName(string name);
        Task<Game> GetGameById(string id);

        Task UpdateGame(string gameId, string status);
        
        Task DeleteGame(string id);
        Task<IEnumerable<Game>> searchGameByCategory(string id);
      
       
        
        
        Task<IEnumerable<Game>> GetGameAfterDelete();
       



    }
}
