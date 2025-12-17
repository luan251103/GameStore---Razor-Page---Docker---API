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
    public class LibraryDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<IEnumerable<Game>> GetUserLibrary(string item)
        {
            var result = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Username == item).SelectMany(o => o.OrderDetails.Select(od => od.Gid))
                .Distinct().ToListAsync();
            var games = await _context.Games
                .Include(c => c.Cids)
                .Where(g => result.Contains(g.Gid))
                .ToListAsync();
            games.ForEach(g => g.Cids = g.Cids.Select(c => new Category { Cid = c.Cid, CategoryName = c.CategoryName }).ToList());
            return games;
        }
    }
}
