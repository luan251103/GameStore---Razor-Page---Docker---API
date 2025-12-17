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
    public class AdminProfileManegementRepository : IAdminProfileManegementRepository
    {
        private AdminProfileManegementDAO _adminProfileManegementDAO;


        public AdminProfileManegementRepository(AdminProfileManegementDAO adminProfileManegementDAO)
        {
            _adminProfileManegementDAO = adminProfileManegementDAO; 
        }

        public async Task Delete(string id) => await _adminProfileManegementDAO.Delete(id);

        public async Task<Profile> GetById(string id) => await _adminProfileManegementDAO.GetById(id);

        public async Task<IEnumerable<Profile>> GetDeleteSeller() => await _adminProfileManegementDAO.GetDeleteSeller();

        public async Task<IEnumerable<Profile>> GetListAll() => await _adminProfileManegementDAO.GetListAll();

        public async Task<IEnumerable<Profile>> GetSellerAll() => await _adminProfileManegementDAO.GetSellerAll();
    }
}
