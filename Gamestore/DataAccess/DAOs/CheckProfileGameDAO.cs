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
    public class CheckProfileGameDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        /**
         * Kiểm tra game đã có trong Library chưa
         */
        public async Task<bool> GetCheckLibrary(string username, string Gid)
        {

            var exists = await (from o in _context.Orders
                                join od in _context.OrderDetails on o.Oid equals od.Oid
                                join g in _context.Games on od.Gid equals g.Gid
                                where o.Username == username && g.Gid == Gid
                                select o).AnyAsync();

            return exists;
        }

        /**
         * Lấy profile theo username
         */
        public async Task<Profile> GetProfileByUsername(string id)
        {
            var item = await _context.Profiles.Include(g => g.GidsNavigation).ThenInclude(c => c.Cids).FirstOrDefaultAsync(c => c.Username == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }

        /**
         * Lấy danh sách game trong library theo profile
         */
        public async Task<IEnumerable<Game>> GetUserLibrary(Profile item)
        {
            var result = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Username == item.Username).SelectMany(o => o.OrderDetails.Select(od => od.Gid))
                .Distinct().ToListAsync();
            var games = await _context.Games
                .Where(g => result.Contains(g.Gid)).Include(c => c.Cids)
                .ToListAsync();
            return games;
        }

        /**
         * Lấy danh sách tài khoảng theo loại tài khoản
         */
        public async Task<IEnumerable<Profile>> GetUserByType(string type)
        {
            var item = await _context.Profiles.
                Where(p => p.Type == type)
                .ToListAsync();
            return item;
        }
    }
}
