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
    public class AdminProfileWaitListRepocitory : IAdminProfileWaitListRepocitory
    {

        private AdminProfileWaitListDAO _adminProfileWaitListDAO;

        public AdminProfileWaitListRepocitory( AdminProfileWaitListDAO adminProfileWaitListDAO)
        {
            _adminProfileWaitListDAO = adminProfileWaitListDAO;
        }   

        public async Task<Profile> ApproveSeller(string username) => await _adminProfileWaitListDAO.ApproveSeller(username);

        public async Task<IEnumerable<Profile>> GetDeleteSeller() => await _adminProfileWaitListDAO.GetDeleteSeller();

        public async Task<IEnumerable<Profile>> GetSellerAll() => await _adminProfileWaitListDAO.GetSellerAll();

        public async Task<IEnumerable<Profile>> GetSellerApproveAll() => await _adminProfileWaitListDAO.GetSellerApproveAll();
    }
}
