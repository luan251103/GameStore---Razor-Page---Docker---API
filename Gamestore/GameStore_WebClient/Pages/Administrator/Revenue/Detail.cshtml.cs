using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RevenueManagement_API.DTO;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Administrator.Revenue
{
    public class DetailModel : PageModel
    {
        //private readonly IMoneyManagementSevice _moneyManagementSevice;
        //private readonly IGameService _gameService;

        private readonly HttpClient client = null;
        private string MoneyManagementApiUrl = "";
        private string GameInfoApiUrl = "";

        public DetailModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            MoneyManagementApiUrl = "http://localhost:9000/apigateway/RevenueManagement";
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }


        public Models.Models.Game game { get; set; }
        public IEnumerable<GameRevenueDTO> detailGameRevenue { get; set; }
        public List<DateOnly> dateNames { get; set; }
        public List<long> dateRevenue { get; set; }

        public async Task<IActionResult> OnGetAsync(string seller, string id)
        {
            var admin = Request.Cookies["AdminName"];

            if (admin == null)
            {
                return RedirectToPage("/Home/Index");
            }

            detailGameRevenue = await GetGameRevenue(seller, id);
            game = await GetGameById(id);

            dateNames = detailGameRevenue
                .Select(x => DateOnly.FromDateTime(x.Date))
                .Distinct()
                .ToList();

            dateRevenue = dateNames
                .Select(date => detailGameRevenue
                    .Where(x => DateOnly.FromDateTime(x.Date) == date)
                    .Sum(x => x.SellerPlusMoney))
                .ToList();

            ViewData["DateNames"] = dateNames;
            ViewData["DateRevenue"] = dateRevenue;

            return Page();
        }

        /**
         * Lấy danh sách doanh thu theo sellername và game id
         **/
        private async Task<IEnumerable<GameRevenueDTO>> GetGameRevenue(string sellername, string id)
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetGameRevenue?sellerName={sellername}&gameId={id}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<GameRevenueDTO> gameRevenues;

            try
            {
                gameRevenues = JsonSerializer.Deserialize<List<GameRevenueDTO>>(strData, options);
            }
            catch
            {
                gameRevenues = new List<GameRevenueDTO>();
            }

            return gameRevenues;
        }

        /**
         * Lấy game theo id
         **/
        private async Task<Models.Models.Game> GetGameById(string id)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetGameByID/{id}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Models.Models.Game game;

            try
            {
                game = JsonSerializer.Deserialize<Models.Models.Game>(strData, options);
            }
            catch
            {
                game = new Models.Models.Game();
            }

            return game;
        }
    }
}
