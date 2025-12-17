using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAdminGameManagementRepocitory
    {
        Task<IEnumerable<Game>> GetListAll();
        Task<IEnumerable<Game>> GetTopSaleGameList();
        Task<IEnumerable<Game>> GetNewGameList();
        Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName);
        Task<Game> GetById(string id);
        Task<IEnumerable<Game>> GetGamesByGameName(string name);
        Task Update(string gameId, string status);
        Task Delete(string id);
        Task<IEnumerable<Game>> GetGameDelete();
        Task<IEnumerable<Game>> searchGameByCategory(string id);
         


    }
}
