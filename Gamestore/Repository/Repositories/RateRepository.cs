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
    public class RateRepository : IRateRepository
    {
        private RateDAO _DAO;
        public RateRepository(RateDAO item)
        {
            _DAO = item;
        }
        public async Task<IEnumerable<Feedback>> GetAllFeedback() => await _DAO.GetAllFeedback();
        public async Task<Feedback> GetSpecificOne(string id, string gid) => await _DAO.GetSpecificOne(id, gid);
        public async Task<bool> AddFeedback(Feedback item, string item2) => await _DAO.AddFeedback(item, item2);
        public async Task UpdateFeedback(Feedback item) => await _DAO.UpdateFeedback(item);
        public async Task DeleteSpecificOne(string id, string gid) => await _DAO.DeleteSpecificOne(id, gid);
        public async Task<IEnumerable<Feedback>> GetAllFeedbackOfSpecificGame(string gid) => await _DAO.GetAllFeedbackOfSpecificGame(gid);
    }
}
