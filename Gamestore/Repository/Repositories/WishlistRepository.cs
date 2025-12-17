using DataAccess.DAOs;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private WishlistDAO _DAO;
        public WishlistRepository(WishlistDAO item)
        {
            _DAO = item;
        }
        public async Task<IEnumerable<Game>> GetUserWishlist(string item) => await _DAO.GetUserWishlist(item);
        public async Task UpdateWishlist(string item, string item2) => await _DAO.UpdateWishlist(item, item2);
    }
}
