using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAdminProfileManegementRepository
    {

        Task<IEnumerable<Profile>> GetListAll();

        Task<Profile> GetById(string id);

        Task<IEnumerable<Profile>> GetSellerAll();


        Task Delete(string id);


        Task<IEnumerable<Profile>> GetDeleteSeller();

    }
}
