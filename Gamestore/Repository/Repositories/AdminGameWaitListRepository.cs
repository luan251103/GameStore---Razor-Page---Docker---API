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
    public class AdminGameWaitListRepository : IAdminGameWaitListRepository
    {

        private AdminGameWaitListDAO _dao;
        public AdminGameWaitListRepository(AdminGameWaitListDAO dao)
        {
            _dao = dao;
        }

        public async Task<Game> ApproveGame(string username) => await _dao.ApproveGame(username);
        public async Task<IEnumerable<Game>> GetGameApproveAll() => await _dao.GetGameApproveAll();

        public async Task<IEnumerable<Game>> GetListAll() => await _dao.GetListAll();
    }
}
