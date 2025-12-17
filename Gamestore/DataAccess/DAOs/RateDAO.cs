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
    public class RateDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<IEnumerable<Feedback>> GetAllFeedback()
        {
            return await _context.Feedbacks.ToListAsync();
        }

        // Get a Feedback by Id
        public async Task<Feedback> GetSpecificOne(string id, string gid)
        {
            var item = await _context.Feedbacks.FirstOrDefaultAsync(c => c.Gid == gid && c.Username == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }

        // Add a new Feedback
        public async Task<bool> AddFeedback(Feedback item, string item2)
        {
            var check = await GetSpecificOne(item2, item.Gid);
            if (check != null) {
                return false;
            }
            item.Username = item2;
            item.Date = DateTime.Now;
            item.Status = "Active";
            _context.Feedbacks.Add(item);
            await _context.SaveChangesAsync();
            return true;
        }

        // Update an existing Feedback
        public async Task UpdateFeedback(Feedback item)
        {
            var existingItem = await GetSpecificOne(item.Username, item.Gid);
            if (existingItem != null)
            {
                _context.Entry(existingItem).CurrentValues.SetValues(item);
                await _context.SaveChangesAsync();
            }
        }

        // Delete a Feedback by Id
        public async Task DeleteSpecificOne(string id, string gid)
        {
            var item = await GetSpecificOne(id, gid);
            if (item != null)
            {
                _context.Feedbacks.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Feedback>> GetAllFeedbackOfSpecificGame(string gid)
        {
            var item = await _context.Feedbacks.Where(g => g.Gid == gid).OrderByDescending(d => d.Date).ToListAsync();
            if (item == null)
            {
                return null;
            }
            return item;
        }
    }
}
