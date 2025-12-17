using DataAccess.DAOs;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private LibraryDAO _DAO;
        public LibraryRepository(LibraryDAO item)
        {
            _DAO = item;
        }
        public async Task<IEnumerable<Game>> GetUserLibrary(string item) => await _DAO.GetUserLibrary(item);
    }
}
