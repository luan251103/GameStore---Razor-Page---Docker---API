using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IRateRepository
    {
        Task<IEnumerable<Feedback>> GetAllFeedback();
        Task<Feedback> GetSpecificOne(string id, string gid);
        Task<bool> AddFeedback(Feedback item, string item2);
        Task UpdateFeedback(Feedback item);
        Task DeleteSpecificOne(string id, string gid);
        Task<IEnumerable<Feedback>> GetAllFeedbackOfSpecificGame(string gid);
    }
}
