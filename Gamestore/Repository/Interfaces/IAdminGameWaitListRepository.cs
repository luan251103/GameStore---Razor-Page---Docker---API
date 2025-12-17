using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAdminGameWaitListRepository
    {

        Task<IEnumerable<Game>> GetListAll();



        Task<Game> ApproveGame(string username);
        Task<IEnumerable<Game>> GetGameApproveAll();


    }
}
