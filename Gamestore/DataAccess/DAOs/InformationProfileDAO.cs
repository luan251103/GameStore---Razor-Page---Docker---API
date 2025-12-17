using Microsoft.EntityFrameworkCore;
using Models;
using Models.Models;
using Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAOs
{
    public class InformationProfileDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<Profile> GetByUsername(string username)
        {
            var item = await _context.Profiles.Include(g => g.GidsNavigation).ThenInclude(c => c.Cids).FirstOrDefaultAsync(c => c.Username == username);
            if (item == null)
            {
                return null;
            }
            return item;
        }
        public async Task<IEnumerable<Purchase>> GetCountLibrary(string username)
        {
            /*var resultTemp = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Username == profile.Username)
                .SelectMany(o => o.OrderDetails).ToListAsync();*/

            var result = await (from o in _context.Orders
                                join od in _context.OrderDetails on o.Oid equals od.Oid
                                join g in _context.Games on od.Gid equals g.Gid
                                where o.Username == username
                                orderby o.Date descending
                                select new Purchase
                                {
                                    OID = o.Oid,
                                    GameName = g.GameName,
                                    Price = g.Price,
                                    Date = o.Date
                                }).ToListAsync();

            return result;
        }
        public async Task<bool> ChangePassword(string username, string password)
        {
            try
            {
                var temp = await _context.Profiles.FirstOrDefaultAsync(f => f.Username == username);
                temp.Password = GetMd5(password);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public static string GetMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                // Convert the input string to a byte array and compute the hash.
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to a hexadecimal string.
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }
        public async Task<Boolean> ChangeInformation(string username, string fullname, string gender, DateTime? birthDate)
        {
            try
            {
                var temp = await _context.Profiles.FirstOrDefaultAsync(f => f.Username == username);
                temp.Fullname = fullname;
                temp.Gender = gender;
                temp.Birthday = birthDate;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
