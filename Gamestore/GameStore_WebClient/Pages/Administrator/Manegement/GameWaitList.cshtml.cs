using BussinessLogic.Interfaces;
using DataAccess.DAOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameStore_WebClient.Pages.Administrator.Manegement
{
    public class GameWaitListModel : PageModel
    {
        private readonly AdminGameWaitListDAO _gameService;

        public GameWaitListModel(AdminGameWaitListDAO gameService)
        {
            _gameService = gameService;
        }

        public List<Models.Models.Game> Games { get; set; } = new List<Models.Models.Game>();

        public async Task<IActionResult> OnGetAsync()
        {
            Games = (await _gameService.GetGameApproveAll()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(string id)
        {
            await _gameService.ApproveGame(id);
            return RedirectToPage();
        }
    }
}
