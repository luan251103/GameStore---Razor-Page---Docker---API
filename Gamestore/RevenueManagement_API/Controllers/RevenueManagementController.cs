using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using RevenueManagement_API.DTO;

namespace RevenueManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueManagementController : ControllerBase
    {
        private readonly IMoneyManagementService _moneyManagementService;
        private readonly ICheckProfileGameService _checkProfileGameService;

        public RevenueManagementController(IMoneyManagementService moneyManagementService, ICheckProfileGameService checkProfileGameService)
        {
            _moneyManagementService = moneyManagementService;
            _checkProfileGameService = checkProfileGameService;
        }

        [HttpGet("GetTimeRevenue/{sellerName}")]
        public async Task<IEnumerable<TimeRevenueDTO>> GetTimeRevenue(string sellerName)
        {
            var result = await _moneyManagementService.GetTimeRevenue(sellerName);
            return result.Select(x => new TimeRevenueDTO
            {
                Date = x.date,
                Revenue = x.revenue
            });
        }


        [HttpGet("GetGameRevenue")]
        public async Task<IEnumerable<GameRevenueDTO>> GetGameRevenue([FromQuery] string sellerName, [FromQuery] string gameId)
        {
            var result = await _moneyManagementService.GetGameRevenue(sellerName, gameId);
            return result.Select(x => new GameRevenueDTO
            {
                ID = x.ID,
                Date = x.date,
                CusName = x.cusName,
                GamePrice = x.gamePrice,
                SellerPlusMoney = x.sellerPlusMoney
            });
        }

        [HttpGet("GetWebTotalRevenue")]
        public async Task<IEnumerable<WebTotalRevenueDTO>> GetWebTotalRevenue()
        {
            var result = await _moneyManagementService.GetWebTotalRevenue();
            return result.Select(x => new WebTotalRevenueDTO
            {
                ID = x.ID,
                GID = x.GID,
                Date = x.date,
                SellerMoney = x.sellerMoney,
                PlusMoney = x.plusMoney
            });
        }

        [HttpGet("GetUserByType/{type}")]
        public async Task<IEnumerable<Profile>> GetUserByType(string type)
        {
            return await _checkProfileGameService.GetUserByType(type);
        }

        [HttpGet("GetByMoneyHistoryUsername/{username}")]
        public async Task<IEnumerable<MoneyHistory>> GetMoneyHistoryByUsername(string username)
        {
            return await _moneyManagementService.GetMoneyHistoryByUsername(username);
        }

        [HttpGet("GetCountLibrary/{username}")]
        public async Task<IEnumerable<Models.ViewModel.Purchase>> GetCountLibrary(string username)
        {
            var result = await _moneyManagementService.GetCountLibrary(username);
            return result.Select(x => new Models.ViewModel.Purchase
            {
                OID = x.OID,
                GameName = x.GameName,
                Price = x.Price,
                Date = x.Date
            });
        }
    }
}
