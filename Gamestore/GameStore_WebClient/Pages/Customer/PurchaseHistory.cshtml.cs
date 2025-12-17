using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Customer
{
    public class PurchaseHistoryModel : PageModel
    {
        private readonly HttpClient client = null;
        private string MoneyManagementApiUrl = "";

        //private readonly IProfileService _profileService;

        public PurchaseHistoryModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            MoneyManagementApiUrl = "http://localhost:9000/apigateway/RevenueManagement";
        }


        [BindProperty]
        public IEnumerable<Models.ViewModel.Purchase> OrderDetail { get; set; }
        public string Username { get; set; }

        public async Task OnGetAsync()
        {
            if (Request.Cookies.ContainsKey("Username"))
            {
                Username = Request.Cookies["Username"];
            }
            Username = "Belle99";
            if (Username == null)
            {
                RedirectToPage("/Home/Index");
            }
            //Models.Models.Profile Profile = await _profileService.GetProfileByUsername(Username);

            OrderDetail = await GetCountLibrary(Username);
        }

        /**
         * Lấy danh sách lịch sử mua hàng
         **/
        private async Task<IEnumerable<Models.ViewModel.Purchase>> GetCountLibrary(string username)
        {
            HttpResponseMessage response = await client.GetAsync($"{MoneyManagementApiUrl}/GetCountLibrary/{username}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.ViewModel.Purchase> purchaseHistoryList;

            try
            {
                purchaseHistoryList = JsonSerializer.Deserialize<List<Models.ViewModel.Purchase>>(strData, options);
            }
            catch
            {
                purchaseHistoryList = new List<Models.ViewModel.Purchase>();
            }

            return purchaseHistoryList;
        }
    }
}
