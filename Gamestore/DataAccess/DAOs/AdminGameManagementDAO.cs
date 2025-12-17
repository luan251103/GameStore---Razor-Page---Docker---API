using Microsoft.EntityFrameworkCore;
using Models;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAOs
{
    public class AdminGameManagementDAO
    {



        private readonly MyDbContext _context = new MyDbContext();

        public async Task<IEnumerable<Game>> GetListAll()
        {
            return await _context.Games.ToListAsync();
        }

        public async Task<IEnumerable<Game>> GetTopSaleGameList()
        {
            var topSaleGame = await (from g in _context.Games
                                     join od in _context.OrderDetails on g.Gid equals od.Gid
                                     where g.Status == "Enable"
                                     group g by g into gameGroup
                                     orderby gameGroup.Count() descending
                                     select gameGroup.FirstOrDefault()).Take(8).ToListAsync();

            return topSaleGame;
        }

        public async Task<IEnumerable<Game>> GetNewGameList()
        {
            var newGame = await (from g in _context.Games
                                 where g.Status == "Enable"
                                 orderby g.Date descending
                                 select g).Take(8).ToListAsync();

            return newGame;
        }

        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName)
        {
            var sellerGame = await (from g in _context.Games
                                    where g.Status == "Enable" && g.SellerName == sellerName
                                    orderby g.Date descending
                                    select g).ToListAsync();
            return sellerGame;
        }

        // Get a Game by Id
        public async Task<Game> GetById(string id)
        {
            var item = await _context.Games.Include(g => g.Cids).FirstOrDefaultAsync(c => c.Gid == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }

      
        public async Task<IEnumerable<Game>> GetGamesByGameName(string name)
        {
            var gameList = await _context.Games
                .Where(g => g.Status == "Enable" && g.GameName.ToLower().Contains(name.ToLower()))
                .ToListAsync();
            return gameList;
        }


        // Update an existing Game
        public async Task Update(string gameId, string status)
        {
            var game = await GetById(gameId);
            if (game != null)
            {
                game.Status = status;
                _context.Update(game);
                await _context.SaveChangesAsync();
            }
        }


        // Delete a Game by Id
        public async Task Delete(string id)
        {
            var item = await GetById(id);
            if (item != null)
            {
                if (item.Status == "Disable") item.Status = "Enable";
                else item.Status = "Disable";
                _context.Entry(item).CurrentValues.SetValues(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Game>> GetGameDelete()
        {
            var item = await _context.Games.Where(g => g.Status == "Disable").ToListAsync();
            return item;
        }

        public async Task<IEnumerable<Game>> searchGameByCategory(string id)
        {
            var listGame = await (from g in _context.Games
                                  where g.Cids.Any(g => g.Cid == id)
                                  select g).ToListAsync();
            return listGame;
        }

      
      

    }
}
