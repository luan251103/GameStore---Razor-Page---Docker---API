using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;
using RevenueManagement_API.DTO;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Administrator.Revenue
{
    public class IndexModel : PageModel
    {
        //private readonly IMoneyManagementSevice _moneyManagementSevice;
        //private readonly IProfileService _profileService;

        private readonly HttpClient client = null;
        private string MoneyManagementApiUrl = "";

        public IndexModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            MoneyManagementApiUrl = "http://localhost:9000/apigateway/RevenueManagement";
        }

        public IEnumerable<WebTotalRevenueDTO> totalRevenue { get; set; }
        public IEnumerable<Profile> sellerList { get; set; }
        public List<DateOnly> dateNames { get; set; }
        public List<long> dateRevenue { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
            var admin = Request.Cookies["AdminName"];

            if (admin == null)
            {
                return RedirectToPage("/Home/Index");
            }

            totalRevenue = await GetWebTotalRevene();
            sellerList = await GetUserByType("Seller");

            dateNames = totalRevenue
                .Select(x => DateOnly.FromDateTime(x.Date))
                .Distinct()
                .ToList();

            dateRevenue = dateNames
                .Select(date => totalRevenue
                    .Where(x => DateOnly.FromDateTime(x.Date) == date)
                    .Sum(x => x.PlusMoney))
                .ToList();

            ViewData["DateNames"] = dateNames;
            ViewData["DateRevenue"] = dateRevenue;

            return Page();
        }

        /**
         * Lấy danh sách doanh thu toàn web
         **/
        private async Task<IEnumerable<WebTotalRevenueDTO>> GetWebTotalRevene()
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetWebTotalRevenue");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<WebTotalRevenueDTO> totalRevenues;

            try
            {
                totalRevenues = JsonSerializer.Deserialize<List<WebTotalRevenueDTO>>(strData, options);
            }
            catch
            {
                totalRevenues = new List<WebTotalRevenueDTO>();
            }

            return totalRevenues;
        }

        /**
         * Lấy danh sách tài khoản theo type
         **/
        private async Task<IEnumerable<Models.Models.Profile>> GetUserByType(string type)
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetUserByType/{type}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.Models.Profile> userList;

            try
            {
                userList = JsonSerializer.Deserialize<List<Models.Models.Profile>>(strData, options);
            }
            catch
            {
                userList = new List<Models.Models.Profile>();
            }

            return userList;
        }
    }
}
