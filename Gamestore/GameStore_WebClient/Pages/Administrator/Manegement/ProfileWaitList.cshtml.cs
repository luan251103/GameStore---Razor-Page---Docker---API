using BussinessLogic.Interfaces;
using DataAccess.DAOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;

namespace GameStore_WebClient.Pages.Administrator.Manegement
{
    public class ProfileWaitListModel : PageModel
    {
        private readonly AdminProfileWaitListDAO _profileService;

        public ProfileWaitListModel(AdminProfileWaitListDAO profileService)
        {
            _profileService = profileService;
        }

        public List<Profile> SellersWaiting { get; set; } = new();
        public List<Profile> SellersDeleted { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            SellersWaiting = (await _profileService.GetSellerApproveAll()).ToList();
            SellersDeleted = (await _profileService.GetDeleteSeller()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(string username)
        {
            await _profileService.ApproveSeller(username);
            return RedirectToPage();
        }
    }
}
