using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Game
{
    public class SellerGamesModel : PageModel
    {
        //private readonly IGameService _gameService;
        private readonly HttpClient client = null;
        private string GameInfoApiUrl = "";

        public SellerGamesModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }

        [BindProperty]
        public IEnumerable<Models.Models.Game> sellerGames { get; set; }

        public async Task OnGetAsync(string seller)
        {
            sellerGames = await GetGamesBySellerName(seller);
        }

        /**
         * Lấy danh sách game theo sellername
         **/
        private async Task<IEnumerable<Models.Models.Game>> GetGamesBySellerName(string sellername)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetSellerGamesBySellerName/{sellername}");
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
