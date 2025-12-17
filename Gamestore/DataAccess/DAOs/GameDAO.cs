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
    public class GameDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        /**
         * Lấy danh sách feedback theo game id
         */
        public async Task<IEnumerable<Feedback>> GetAllFeedbackByGID(string gid)
        {
            var item = await _context.Feedbacks.Where(g => g.Gid == gid).OrderByDescending(d => d.Date).ToListAsync();
            if (item == null)
            {
                return null;
            }
            return item;
        }

        /**
         * Lấy danh sách thể loại theo game id
         */
        public async Task<IEnumerable<Category>> GetCategoriesByGameId(string id)
        {
            var categoriesList = await (from c in _context.Categories
                                        where c.Gids.Any(g => g.Gid == id)
                                        select c).ToListAsync();

            return categoriesList;
        }

        /**
         * Lấy toàn bộ danh sách game với status là enable
         **/
        public async Task<IEnumerable<Game>> GetListAll()
        {
            return await _context.Games.Where(c => c.Status == "Enable").ToListAsync();
        }

        /**
         * Lấy top 8 game mới nhất với status là enable
         **/
        public async Task<IEnumerable<Game>> GetNewGameList()
        {
            var newGame = await (from g in _context.Games
                                 where g.Status == "Enable"
                                 orderby g.Date descending
                                 select g).Take(8).ToListAsync();

            return newGame;
        }

        /**
         * Lấy top 8 game bán chạy nhất với status là enable
         **/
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

        /**
         * Lấy thông tin game theo game id
         */
        public async Task<Game> GetGameById(string id)
        {
            var item = await _context.Games.Include(g => g.Cids).FirstOrDefaultAsync(c => c.Gid == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }

        /**
         * Lấy danh sách game theo seller Name
         */
        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellerName)
        {
            var sellerGame = await (from g in _context.Games
                                    where g.Status == "Enable" && g.SellerName == sellerName
                                    orderby g.Date descending
                                    select g).ToListAsync();
            return sellerGame;
        }

        /**
         * Tìm kiếm game theo tên game
         */
        public async Task<IEnumerable<Game>> GetGamesByGameName(string name)
        {
            var gameList = await _context.Games
                .Where(g => g.Status == "Enable" && g.GameName.ToLower().Contains(name.ToLower()))
                .ToListAsync();
            return gameList;
        }
        public async Task<IEnumerable<Game>> searchGameByCategory(string id)
        {
            var listGame = await (from g in _context.Games
                                  where g.Cids.Any(g => g.Cid == id)
                                  select g).ToListAsync();
            return listGame;
        }
        public async Task AddCard(string gid, string uid)
        {
            var user = await _context.Profiles.FindAsync(uid);
            var game = await _context.Games.FindAsync(gid);

            if (user != null && game != null)
            {
                game.Usernames.Add(user);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Game>> GetCard(string uid)
        {
            var user = await _context.Profiles
                                     .Include(p => p.Gids)
                                     .FirstOrDefaultAsync(p => p.Username == uid);

            if (user == null || !user.Gids.Any())
            {
                return Enumerable.Empty<Game>();
            }

            return user.Gids;
        }
        public async Task DeleteCard(string gid, string uid)
        {
            var user = await _context.Profiles.FindAsync(uid);
            var game = await _context.Games.FindAsync(gid);

            if (user != null && game != null)
            {
                game.Usernames.Remove(user);
            }

            await _context.SaveChangesAsync();
        }
        public async Task<bool> CheckCart(string uid, string gid)
        {
            var check = await _context.Profiles
                .Include(p => p.Gids)
                .AnyAsync(p => p.Username == uid && p.Gids.Any(g => g.Gid == gid));

            return check;
        }
    }
}
