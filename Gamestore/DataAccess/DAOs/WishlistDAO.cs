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
    public class WishlistDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<IEnumerable<Game>> GetUserWishlist(string item)
        {
            var result = await _context.Profiles
                        .Where(o => o.Username == item)
                        .SelectMany(p => p.GidsNavigation)
                        .ToListAsync();
            return result;
        }

        public async Task UpdateWishlist(string item, string item2)
        {
            var result = await _context.Profiles.Include(g => g.GidsNavigation).FirstOrDefaultAsync(o => o.Username == item);
            var game = await _context.Games.FirstOrDefaultAsync(g => g.Gid == item2);
            if (result != null && item2 != null && game != null && !result.GidsNavigation.Contains(game))
                result.GidsNavigation.Add(game);
            else
                result.GidsNavigation.Remove(game);
            await _context.SaveChangesAsync();
        }
    }
}
