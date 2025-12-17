using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IAdminGameWaitListService
    {
        Task<IEnumerable<Game>> GetListAllGame();

        Task<Game> ApproveGame(string username);
        Task<IEnumerable<Game>> GetGameApproveAll();
    }
}
