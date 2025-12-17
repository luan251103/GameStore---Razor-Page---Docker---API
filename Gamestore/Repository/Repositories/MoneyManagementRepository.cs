using DataAccess.DAOs;
using Models.Models;
using Models.ViewModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class MoneyManagementRepository : IMoneyManagementRepository
    {
        private MoneyManagementDAO _moneyManagementDAO;
        public MoneyManagementRepository(MoneyManagementDAO moneyManagementDAO)
        {
            _moneyManagementDAO = moneyManagementDAO;
        }
        public async Task<IEnumerable<(DateTime date, long revenue)>> GetTimeRevenue(string sellerName) => await _moneyManagementDAO.GetTimeRevenue(sellerName);
        public async Task<IEnumerable<(string ID, DateTime date, string cusName, long gamePrice, long sellerPlusMoney)>> GetGameRevenue(string sellerName, string gameId) => await _moneyManagementDAO.GetGameRevenue(sellerName, gameId);
        public async Task<IEnumerable<(string ID, string GID, DateTime date, long sellerMoney, long plusMoney)>> GetWebTotalRevenue() => await _moneyManagementDAO.GetWebTotalRevenue();
        public async Task<IEnumerable<MoneyHistory>> GetMoneyHistoryByUsername(string user) => await _moneyManagementDAO.GetMoneyHistoryByUsername(user);
        public async Task<IEnumerable<Purchase>> GetCountLibrary(string user) => await _moneyManagementDAO.GetCountLibrary(user);
        public async Task Add(MoneyManagement item) => await _moneyManagementDAO.Add(item);
    }
}
