using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IWishlistService
    {
        Task<IEnumerable<Game>> GetUserWishlist(string item);
        Task UpdateWishlist(string item, string item2);
    }
}
