using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAdminProfileWaitListRepocitory
    {
        Task<IEnumerable<Profile>> GetSellerAll();

        Task<IEnumerable<Profile>> GetSellerApproveAll();

        Task<Profile> ApproveSeller(string usename);

        Task<IEnumerable<Profile>> GetDeleteSeller();

    }
}
