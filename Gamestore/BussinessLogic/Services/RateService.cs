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
    public class RateService : IRateService
    {
        private IRateRepository _repo;
        public RateService(IRateRepository item)
        {
            _repo = item;
        }
        public async Task<IEnumerable<Feedback>> GetAllFeedback() => await _repo.GetAllFeedback();
        public async Task<Feedback> GetSpecificOne(string id, string gid) => await _repo.GetSpecificOne(id, gid);
        public async Task<bool> AddFeedback(Feedback item, string item2) => await _repo.AddFeedback(item, item2);
        public async Task UpdateFeedback(Feedback item) => await _repo.UpdateFeedback(item);
        public async Task DeleteSpecificOne(string id, string gid) => await _repo.DeleteSpecificOne(id, gid);
        public async Task<IEnumerable<Feedback>> GetAllFeedbackOfSpecificGame(string gid) => await _repo.GetAllFeedbackOfSpecificGame(gid);
    }
}
