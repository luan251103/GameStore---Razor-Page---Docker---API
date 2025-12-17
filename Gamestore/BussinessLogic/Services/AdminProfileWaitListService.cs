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
    public class AdminProfileWaitListService : IAdminProfileWaitListService
    {

        private readonly IAdminProfileWaitListRepocitory _adminProfileWaitListRepocitory;


        public AdminProfileWaitListService(IAdminProfileWaitListRepocitory adminProfileWaitListRepocitory)
        {
            _adminProfileWaitListRepocitory = adminProfileWaitListRepocitory;
        }   

        public async Task<Profile> ApproveSeller(string username)
        {
            return await _adminProfileWaitListRepocitory.ApproveSeller(username);
        }

        public async Task<IEnumerable<Profile>> GetDeleteSeller()
        {
            return await _adminProfileWaitListRepocitory.GetDeleteSeller();
        }

        public async Task<IEnumerable<Profile>> GetSellerAll()
        {
            return await _adminProfileWaitListRepocitory.GetSellerAll();
        }

        public async Task<IEnumerable<Profile>> GetSellerApproveAll()
        {
            return await _adminProfileWaitListRepocitory.GetSellerApproveAll();
        }
    }
}
