using Microsoft.EntityFrameworkCore;
using Models;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAOs
{
    public class MoneyManagementDAO
    {
        private readonly MyDbContext _context = new MyDbContext();
        public async Task<IEnumerable<(DateTime date, long revenue)>> GetTimeRevenue(string sellerName)
        {
            var result = await (from mm in _context.MoneyManagements
                                join od in _context.OrderDetails on mm.Odid equals od.Odid
                                join g in _context.Games on od.Gid equals g.Gid
                                where g.SellerName == sellerName
                                orderby mm.Date
                                select new
                                {
                                    Date = mm.Date,
                                    Revenue = mm.SellerMoney
                                }).ToListAsync();
            return result.Select(x => (x.Date, x.Revenue));
        }

        public async Task<IEnumerable<(string ID, DateTime date, string cusName, long gamePrice, long sellerPlusMoney)>> GetGameRevenue(string sellerName, string gameId)
        {
            var result = await (from mm in _context.MoneyManagements
                                join od in _context.OrderDetails on mm.Odid equals od.Odid
                                join o in _context.Orders on od.Oid equals o.Oid
                                join g in _context.Games on od.Gid equals g.Gid
                                where g.SellerName == sellerName
                                && g.Gid == gameId
                                orderby mm.Date
                                select new
                                {
                                    ID = od.Odid,
                                    date = mm.Date,
                                    cusName = o.Username,
                                    gamePrice = od.Price,
                                    sellerPlusMoney = mm.SellerMoney
                                }).ToListAsync();
            return result.Select(x => (x.ID, x.date, x.cusName, x.gamePrice, x.sellerPlusMoney));
        }

        public async Task<IEnumerable<(string ID, string GID, DateTime date, long sellerMoney, long plusMoney)>> GetWebTotalRevenue()
        {
            var result = await (from mm in _context.MoneyManagements
                                join od in _context.OrderDetails on mm.Odid equals od.Odid
                                join g in _context.Games on od.Gid equals g.Gid
                                orderby mm.Date
                                select new
                                {
                                    ID = od.Odid,
                                    GID = od.Gid,
                                    date = mm.Date,
                                    sellerMoney = mm.SellerMoney,
                                    plusMoney = mm.Admoney
                                }).ToListAsync();
            return result.Select(x => (x.ID, x.GID, x.date, x.sellerMoney, x.plusMoney));
        }

        /**
         * Lấy lịch sử nạp tiền theo username
         */
        public async Task<IEnumerable<MoneyHistory>> GetMoneyHistoryByUsername(string user)
        {
            return await _context.MoneyHistories
                .Where(c => c.Username == user)
                .ToListAsync();
        }

        /**
         * Lấy danh sách game đã thanh toán theo username
         */
        public async Task<IEnumerable<Models.ViewModel.Purchase>> GetCountLibrary(string user)
        {
            /*var resultTemp = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Username == profile.Username)
                .SelectMany(o => o.OrderDetails).ToListAsync();*/

            var result = await (from o in _context.Orders
                                join od in _context.OrderDetails on o.Oid equals od.Oid
                                join g in _context.Games on od.Gid equals g.Gid
                                where o.Username == user
                                orderby o.Date descending
                                select new Models.ViewModel.Purchase
                                {
                                    OID = o.Oid,
                                    GameName = g.GameName,
                                    Price = g.Price,
                                    Date = o.Date
                                }).ToListAsync();

            return result;
        }
        public async Task Add(MoneyManagement item)
        {
            _context.MoneyManagements.Add(item);
            await _context.SaveChangesAsync();
        }
    }
}
