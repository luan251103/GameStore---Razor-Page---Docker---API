using Models.Models;
using Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
    public interface IInformationProfileService
    {
        Task<Profile> GetByUsername(string username);
        Task<IEnumerable<Purchase>> GetCountLibrary(string username);
        Task<bool> ChangePassword(string username, string password);
        Task<Boolean> ChangeInformation(string username, string fullname, string gender, DateTime? birthDate);
    }
}
