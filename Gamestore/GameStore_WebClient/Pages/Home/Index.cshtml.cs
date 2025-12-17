using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Home
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient client = null;
        private string GameInfoApiUrl = "";

        public IndexModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }


        [BindProperty]
        public IEnumerable<Models.Models.Game> Games { get; set; }
        [BindProperty]
        public IEnumerable<Models.Models.Game> TopNewGames { get; set; }
        [BindProperty]
        public IEnumerable<Models.Models.Game> TopSaleGames { get; set; }

        public async Task OnGetAsync()
        {

            Games = await GetGameList("GetAllGames");

            TopNewGames = await GetGameList("GetNewGames");

            TopSaleGames = await GetGameList("GetTopSaleGames");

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
