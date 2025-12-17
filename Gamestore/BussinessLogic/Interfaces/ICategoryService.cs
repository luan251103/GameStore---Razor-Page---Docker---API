using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Interfaces
{
	public interface ICategoryService
	{
		Task<IEnumerable<Models.Models.Category>> GetListAllCategory();
		Task<Models.Models.Category> GetCategoryById(string id);
		Task<IEnumerable<Models.Models.Category>> GetCategoriesByGameId(string id);

    }
}
