using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IWishlistRepository
    {
        Task<IEnumerable<Game>> GetUserWishlist(string item);
        Task UpdateWishlist(string item, string item2);
    }
}
