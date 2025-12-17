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
    public class AdminGameWaitListDAO
    {
        private readonly MyDbContext _dbContext= new MyDbContext();





        public async Task<IEnumerable<Game>> GetListAll()
        {
            return await _dbContext.Games.Where(c => c.Status == "Enable").ToListAsync();
        }


        public async Task<Game> ApproveGame(string username)
        {
            var item = await _dbContext.Games.FirstOrDefaultAsync(i => i.Gid == username);
            if (item == null)
            {
                return null;
            }
            item.Status = "Enable";
            _dbContext.Update(item);
            await _dbContext.SaveChangesAsync();
            return item;
        }



        public async Task<IEnumerable<Game>> GetGameApproveAll()
        {
            return await _dbContext.Games.Where(t => t.Status == "Waiting").ToListAsync();
        }

    }
}
