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
    public class AddMoneyRepository : IAddMoneyRepository
    {
        private AddMoneyDAO _DAO;

        public AddMoneyRepository(AddMoneyDAO dAO)
        {
            _DAO = dAO;
        }

        public async Task Add(MoneyHistory item) => await _DAO.Add(item);
        public async Task<MoneyHistory> GetById(string id) => await _DAO.GetById(id);
        public async Task Update(MoneyHistory item) => await _DAO.Update(item);
    }
}
