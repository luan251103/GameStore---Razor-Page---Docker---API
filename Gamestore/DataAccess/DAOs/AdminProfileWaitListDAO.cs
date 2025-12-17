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
    public class AdminProfileWaitListDAO
    {
        private readonly MyDbContext _dbContext = new MyDbContext();


        public async Task<IEnumerable<Profile>> GetSellerAll()
        {
            var item = await _dbContext.Profiles.Where(s => s.Type == "Seller" && s.Status == "Enable").ToListAsync();
            return item;
        }


        public async Task<Profile>ApproveSeller(string username)
        {
            var item = await _dbContext.Profiles.FirstOrDefaultAsync(i => i.Username == username);
            if (item == null)
            {
                return null;
            }
            item.Status = "Enable";
            _dbContext.Update(item);
            await _dbContext.SaveChangesAsync();
            return item;
        }

        public async Task<IEnumerable<Profile>> GetSellerApproveAll()
        {
            return await _dbContext.Profiles.Where(t => t.Status == "Waiting").ToListAsync();
        }
    

        public async Task<IEnumerable<Profile>> GetDeleteSeller()
        {
            var item = await _dbContext.Profiles.Where(g => g.Status == "Disable").ToListAsync();
            return item;
        }






    }
}
