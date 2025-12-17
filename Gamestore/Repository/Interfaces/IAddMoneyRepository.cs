using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAddMoneyRepository
    {
        Task Add(MoneyHistory item);
        Task<MoneyHistory> GetById(string id);
        Task Update(MoneyHistory item);
    }
}
