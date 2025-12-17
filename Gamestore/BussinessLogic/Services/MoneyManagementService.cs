using BussinessLogic.Interfaces;
using Models.Models;
using Models.ViewModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class MoneyManagementService : IMoneyManagementService
    {
        private readonly IMoneyManagementRepository _repo;

        public MoneyManagementService(IMoneyManagementRepository repo)
        {  
            _repo = repo; 
        }

        public async Task<IEnumerable<(DateTime date, long revenue)>> GetTimeRevenue(string sellerName)
        {
            return await _repo.GetTimeRevenue(sellerName);
        }

        public async Task<IEnumerable<(string ID, DateTime date, string cusName, long gamePrice, long sellerPlusMoney)>> GetGameRevenue(string sellerName, string gameId)
        {
            return await _repo.GetGameRevenue(sellerName, gameId);
        }

        public async Task<IEnumerable<(string ID, string GID, DateTime date, long sellerMoney, long plusMoney)>> GetWebTotalRevenue()
        {
            return await _repo.GetWebTotalRevenue();
        }
        public async Task<IEnumerable<MoneyHistory>> GetMoneyHistoryByUsername(string user)
        {
            return await _repo.GetMoneyHistoryByUsername(user);
        }
        public async Task<IEnumerable<Purchase>> GetCountLibrary(string user) => await _repo.GetCountLibrary(user);
        public async Task Add(MoneyManagement item)
        {
            await _repo.Add(item);
        }
    }
}
