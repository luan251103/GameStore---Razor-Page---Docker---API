using BussinessLogic.Interfaces;
using Models.Models;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogic.Services
{
    public class AdminProfileManegementService : IAdminProfileManegementService
    {

        private readonly IAdminProfileManegementRepository _repository;


        public AdminProfileManegementService(IAdminProfileManegementRepository adminProfileManegementRepository)
        {
            _repository = adminProfileManegementRepository;
        }


        public async Task DeleteProfile(string id)
        {
            // Thêm logic nghiệp vụ nếu cần
            await _repository.Delete(id);
        }

        public async Task<Profile> GetProfileByUserId(string id)
        {
            return await _repository.GetById(id);
        }

        public async Task<IEnumerable<Profile>> GetDeleteSeller()
        {
            return await _repository.GetDeleteSeller();
        }

        public async Task<IEnumerable<Profile>> GetListAllProfile()
        {
            return await _repository.GetListAll();
        }

        public async Task<IEnumerable<Profile>> GetSellerAll()
        {
            return await _repository.GetSellerAll();
        }
    }
}
