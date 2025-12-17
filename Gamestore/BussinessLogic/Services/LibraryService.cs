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
    public class LibraryService : ILibraryService
    {
        private ILibraryRepository _repo;
        public LibraryService(ILibraryRepository item)
        {
            _repo = item;
        }
        public async Task<IEnumerable<Game>> GetUserLibrary(string item) => await _repo.GetUserLibrary(item);
    }
}
