using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface ISellerService
    {
        Task<IEnumerable<Category>> GetAllCate();
        Task<Game> GetGameDetails(string id);
        Task<List<Category>> GetCategoriesOfThisGame(string item);
        Task AddGame(Game item, List<string> item2);
        Task UpdateGame(Game item, List<string> item2);
        Task DeleteGame(string id);
        Task<IEnumerable<Game>> GetMyGames(string sellername);
    }
}
