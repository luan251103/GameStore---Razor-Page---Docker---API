using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Customer
{
    public class FundsHistoryModel : PageModel
    {
        //private readonly IMoneyHistoryService _moneyHistoryService;

        private readonly HttpClient client = null;
        private string MoneyManagementApiUrl = "";

        public FundsHistoryModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            MoneyManagementApiUrl = "http://localhost:9000/apigateway/RevenueManagement";
        }
        public IEnumerable<MoneyHistory> moneyHistories { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
            var user = Request.Cookies["Username"];
            if (user == null)
            {
                return RedirectToPage("/Home/Index");
            }
            moneyHistories = await GetMoneyHistoryByUsername(user);

            return Page();
        }

        /**
         * Lấy danh sách lịch sử nạp tiền
         **/
        private async Task<IEnumerable<MoneyHistory>> GetMoneyHistoryByUsername(string username)
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetByMoneyHistoryUsername/{username}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<MoneyHistory> moneyHistoryList;

            try
            {
                moneyHistoryList = JsonSerializer.Deserialize<List<MoneyHistory>>(strData, options);
            }
            catch
            {
                moneyHistoryList = new List<MoneyHistory>();
            }

            return moneyHistoryList;
        }
    }
}
