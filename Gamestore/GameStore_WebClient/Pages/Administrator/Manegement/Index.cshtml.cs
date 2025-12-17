using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BussinessLogic.Interfaces;
using Models.Models;
using DataAccess.DAOs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using BussinessLogic.Service;



namespace GameStore_WebClient.Pages.Administrator.Manegement
{
    public class IndexModel : PageModel
    {
        private readonly AdminGameManagementDAO _gameService;
        private readonly AdminProfileManegementDAO _profileService;

        public IndexModel(AdminGameManagementDAO gameService, AdminProfileManegementDAO profileService)
        {
            _gameService = gameService;
            _profileService = profileService;
        }
        [BindProperty]
        public List<Models.Models.Game> Games { get; set; } = new();
        [BindProperty]
        public List<Models.Models.Game> GamesD { get; set; } = new();
        [BindProperty]
        public List<Models.Models.Game> GamesW { get; set; } = new();
        [BindProperty]
        public List<Profile> Profiles { get; set; } = new ();
        [BindProperty]
        public List<Profile> ProfilesD { get; set; } = new(); 
        [BindProperty]
        public List<Profile> ProfilesW { get; set; } = new();


        public async Task<IActionResult> OnGetAsync()
        {
            var games = await _gameService.GetListAll();
            var profiles = await _profileService.GetListAll();


            // Phân loại danh sách dựa trên trạng thái
            Games = games.Where(x => x.Status == "Enable").ToList();
            GamesD = games.Where(x => x.Status == "Disable").ToList();
            GamesW = games.Where(x => x.Status == "Waiting").ToList();

            Profiles = profiles.Where(x => x.Status == "Enable").ToList();
            ProfilesD = profiles.Where(x => x.Status == "Disable").ToList();
            ProfilesW = profiles.Where(x => x.Status == "Waiting").ToList();

            return Page();

        }
        public async Task<IActionResult> OnPostDisable(string gid)
        {

            _gameService.Update(gid, "Disable");
            OnGetAsync();
            return RedirectToPage();

        }
        public async Task<IActionResult> OnPostDisableP(string username)
        {

            _profileService.Update(username, "Disable");
            OnGetAsync();
            return RedirectToPage();

        }
        public async Task<IActionResult> OnPostEnable(string gid)
        {

            _gameService.Update(gid, "Enable");
            OnGetAsync();
            return RedirectToPage();

        }
        public async Task<IActionResult> OnPostEnableP(string username)
        {

            _profileService.Update(username, "Enable");
            OnGetAsync();
            return RedirectToPage();

        }
        public async Task<IActionResult> OnPostAccept(string gid)
        {

            _gameService.Update(gid, "Enable");
            OnGetAsync();
            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostAcceptP(string username)
        {

            _profileService.Update(username, "Enable");
            OnGetAsync();
            return RedirectToPage();
        }

    }
}
