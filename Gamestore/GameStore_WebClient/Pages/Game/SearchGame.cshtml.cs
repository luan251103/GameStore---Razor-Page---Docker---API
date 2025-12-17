using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Game
{
    public class SearchGameModel : PageModel
    {
        //private readonly IGameService _gameService;
        private readonly HttpClient client = null;
        private string GameInfoApiUrl = "";

        public SearchGameModel()
        {
            //_gameService = gameService;

            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }

        public IEnumerable<Models.Models.Game> Games { get; set; }
        public async Task OnGetAsync()
        {
            Games = await GetGameList("GetAllGames");
        }
        public async Task<IActionResult> OnGetGamePartialAsync(string searchTerm)
        {

            if (string.IsNullOrEmpty(searchTerm))
            {
                Games = await GetGameList("GetAllGames");
            }
            else
            {
                Games = await GetGamesByGameName(searchTerm);
            }

            return new PartialViewResult
            {
                ViewName = "_GameList",
                ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary<IEnumerable<Models.Models.Game>>(
            ViewData, Games)
            };
        }

        /**
         * Lấy danh sách game theo game name
         **/
        private async Task<IEnumerable<Models.Models.Game>> GetGamesByGameName(string gamename)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetGamesByGameName/{gamename}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.Models.Game> gameList;

            try
            {
                gameList = JsonSerializer.Deserialize<List<Models.Models.Game>>(strData, options);
            }
            catch
            {
                gameList = new List<Models.Models.Game>();
            }

            return gameList;
        }

        /**
         * Lấy danh sách game theo Url
         **/
        private async Task<IEnumerable<Models.Models.Game>> GetGameList(string url)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/{url}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.Models.Game> gameList;

            try
            {
                gameList = JsonSerializer.Deserialize<List<Models.Models.Game>>(strData, options);
            }
            catch
            {
                gameList = new List<Models.Models.Game>();
            }

            return gameList;
        }
    }
}
