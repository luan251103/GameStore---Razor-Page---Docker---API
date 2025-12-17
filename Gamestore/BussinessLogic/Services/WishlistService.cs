using BussinessLogic.Interfaces;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _repo;

        public WishlistService(IWishlistRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Game>> GetUserWishlist(string item) => await _repo.GetUserWishlist(item);
        public async Task UpdateWishlist(string item, string item2) => await _repo.UpdateWishlist(item, item2);
    }
}
