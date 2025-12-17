using BussinessLogic.Interfaces;
using DataAccess.DAOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;

namespace GameStore_WebClient.Pages.Administrator.Manegement
{
    public class ProfielModel : PageModel
    {
        private readonly AdminProfileManegementDAO _profileService;

        public ProfielModel(AdminProfileManegementDAO profileService)
        {
            _profileService = profileService;
        }

        public List<Profile> Profiles { get; set; } = new List<Profile>();
        public List<DateOnly> ProfileDates { get; set; } = new List<DateOnly>();
        public List<int> ProfileCounts { get; set; } = new List<int>();

        public async Task<IActionResult> OnGetAsync()
        {
            var profiles = await _profileService.GetListAll();
            Profiles = profiles.ToList();

            ProfileDates = Profiles
                .Where(p => p.Date != null)
                .Select(p => DateOnly.FromDateTime(p.Date))
                .Distinct()
                .ToList();

            ProfileCounts = ProfileDates
                .Select(date => Profiles.Count(p => DateOnly.FromDateTime(p.Date) == date))
                .ToList();

            ViewData["ProfileDates"] = ProfileDates;
            ViewData["ProfileCounts"] = ProfileCounts;

            return Page();
        }
    }
}
