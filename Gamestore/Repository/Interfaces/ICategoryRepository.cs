using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Models.Models.Category>> GetListAll();
        Task<Models.Models.Category> GetById(string id);
        Task<IEnumerable<Models.Models.Category>> GetCategoriesByGameId(string id);
    }
}
