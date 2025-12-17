using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IAdminProfileManegementService
    {
        Task<IEnumerable<Profile>> GetListAllProfile();

        Task<Profile> GetProfileByUserId(string id);

        Task<IEnumerable<Profile>> GetSellerAll();


        Task DeleteProfile(string id);


        Task<IEnumerable<Profile>> GetDeleteSeller();


    }
}
