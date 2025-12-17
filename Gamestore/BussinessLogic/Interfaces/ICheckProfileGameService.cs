using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface ICheckProfileGameService
    {
        Task<bool> GetCheckLibrary(string username, string Gid);
        Task<Profile> GetProfileByUsername(string id);
        Task<IEnumerable<Game>> GetUserLibrary(Profile item);
        Task<IEnumerable<Profile>> GetUserByType(string type);



    }
}
