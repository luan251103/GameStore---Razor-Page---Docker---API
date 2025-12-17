using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IAdminProfileWaitListService
    {

        Task<Profile> ApproveSeller(string username);


        Task<IEnumerable<Profile>> GetDeleteSeller();

        Task<IEnumerable<Profile>> GetSellerAll();

        Task<IEnumerable<Profile>> GetSellerApproveAll();


    }
}
