using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RevenueManagement_API.DTO;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Administrator.Revenue
{
    public class SellerModel : PageModel
    {
        //private readonly IMoneyManagementSevice _moneyManagementService;
        //private readonly IGameService _gameService;
        //private readonly IProfileService _profileService;
        private readonly HttpClient client = null;
        private string MoneyManagementApiUrl = "";
        private string GameInfoApiUrl = "";

        public SellerModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            MoneyManagementApiUrl = "http://localhost:9000/apigateway/RevenueManagement";
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }

        public IEnumerable<TimeRevenueDTO> timeRevenue { get; set; }
        public IEnumerable<Models.Models.Game> sellerGames { get; set; }

        public List<DateOnly> dateNames { get; set; }
        public List<long> dateRevenue { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var admin = Request.Cookies["AdminName"];

            if (admin == null)
            {
                return RedirectToPage("/Home/Index");
            }



            timeRevenue = await GetTimeRevenue(id);
            sellerGames = await GetGamesBySellerName(id);

            dateNames = timeRevenue
                .Select(x => DateOnly.FromDateTime(x.Date))
                .Distinct()
                .ToList();

            dateRevenue = dateNames
                .Select(date => timeRevenue
                    .Where(x => DateOnly.FromDateTime(x.Date) == date)
                    .Sum(x => x.Revenue))
                .ToList();

            ViewData["DateNames"] = dateNames;
            ViewData["DateRevenue"] = dateRevenue;

            return Page();
        }

        /**
         * Lấy danh sách doanh thu theo sellername
         **/
        private async Task<IEnumerable<TimeRevenueDTO>> GetTimeRevenue(string sellerName)
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetTimeRevenue/{sellerName}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<TimeRevenueDTO> timeRevenues;

            try
            {
                timeRevenues = JsonSerializer.Deserialize<List<TimeRevenueDTO>>(strData, options);
            }
            catch
            {
                timeRevenues = new List<TimeRevenueDTO>();
            }

            return timeRevenues;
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
