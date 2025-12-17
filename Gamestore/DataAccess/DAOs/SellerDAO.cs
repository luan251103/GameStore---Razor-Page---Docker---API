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
    public class SellerDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<IEnumerable<Category>> GetAllCate()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Game> GetGameDetails(string id)
        {
            var item = await _context.Games.FirstOrDefaultAsync(c => c.Gid == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }

        public async Task AddGame(Game item, List<string> item2)
        {
            item.Gid = string.Concat(item.GameName.Split(' ').Select(word => word[0])).ToUpper() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            item.Status = "Waiting";
            item.Date = DateTime.Now;
            foreach (var c in item2)
            {
                var category = _context.Categories.Find(c);
                if (category != null) item.Cids.Add(category);
            }
            _context.Games.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateGame(Game item, List<string> item2)
        {
            var existingItem = await _context.Games.Include(c => c.Cids).FirstOrDefaultAsync(c => c.Gid == item.Gid);
            item.Date = existingItem.Date;
            item.Status = existingItem.Status;
            item.SellerName = existingItem.SellerName;
            item.UpdateDate = DateTime.Now;
            if (existingItem != null)
            {
                existingItem.Cids.Clear();
                await _context.SaveChangesAsync();
                _context.Entry(existingItem).CurrentValues.SetValues(item);
                foreach (var c in item2)
                {
                    var category = _context.Categories.Find(c);
                    if (category != null) existingItem.Cids.Add(category);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteGame(string id)
        {
            var item = await _context.Games.FindAsync(id);
            if (item != null)
            {
                if (item.Status == "Disable") item.Status = "Enable";
                else item.Status = "Disable";
                _context.Entry(item).CurrentValues.SetValues(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Category>> GetCategoriesOfThisGame(string item)
        {
            var result = await _context.Games
                        .Where(g => g.Gid == item)
                        .SelectMany(g => g.Cids)
                        .ToListAsync();
            if (item == null)
            {
                return null;
            }
            return result;
        }

        public async Task<IEnumerable<Game>> GetMyGames(string sellername)
        {
            return await _context.Games.Where(u => u.SellerName == sellername && u.Status != "AbsolutelyInactive").ToListAsync();
        }
    }
}
