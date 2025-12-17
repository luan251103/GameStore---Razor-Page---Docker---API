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
    public class AdminProfileManegementDAO
    {

        private readonly MyDbContext _dbContext= new MyDbContext();

        public async Task<IEnumerable<Profile>> GetListAll()
        {
            return await _dbContext.Profiles.Where(x => x.Type != "Admin").Include(g => g.GidsNavigation).ToListAsync();
        }



        public async Task<Profile> GetById(string id)
        {
            var item = await _dbContext.Profiles.Include(g => g.GidsNavigation).ThenInclude(c => c.Cids).FirstOrDefaultAsync(c => c.Username == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }
        public async Task Update(string username, string status)
        {
            var game = await GetById(username);
            if (game != null)
            {
                game.Status = status;
                _dbContext.Update(game);
                await _dbContext.SaveChangesAsync();
            }
        }




        public async Task<IEnumerable<Profile>> GetSellerAll()
        {
            var item = await _dbContext.Profiles.Where(s => s.Type == "Seller" && s.Status == "Enable").ToListAsync();
            return item;
        }



       


        public async Task Delete(string id)
        {
            var item = await GetById(id);
            if (item != null)
            {
                if (item.Status == "Disable") item.Status = "Enable";
                else item.Status = "Disable";
                _dbContext.Update(item);
                await _dbContext.SaveChangesAsync();
            }
        }




        public async Task<IEnumerable<Profile>> GetDeleteSeller()
        {
            var item = await _dbContext.Profiles.Where(g => g.Status == "Disable").ToListAsync();
            return item;
        }










    }
}
