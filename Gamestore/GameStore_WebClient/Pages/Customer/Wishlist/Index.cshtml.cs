using BussinessLogic.Interfaces;
using BussinessLogic.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Models.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Customer.Wishlist
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient client = null;
        private string UrlApi = "";

        public IndexModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            UrlApi = "http://localhost:9000/apigateway/Wishlist";
        }

        [BindProperty]
        public IEnumerable<Models.Models.Game> _Game { get; set; }

		public async Task<IActionResult> OnGetAsync()
        {
            var cookie = Request.Cookies["Username"];
            HttpResponseMessage response = await client.GetAsync(UrlApi + $"?item={cookie}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            _Game = JsonSerializer.Deserialize<IEnumerable<Models.Models.Game>>(strData, options);
			return Page();

		}

        public async Task<IActionResult> OnPostAsync(string gid)
        {
			var cookie = Request.Cookies["Username"];
            cookie = "Belle99";
            var content = new StringContent(
            JsonSerializer.Serialize(new { cookie, gid }),
            Encoding.UTF8,
            "application/json");

            HttpResponseMessage response = await client.PutAsync($"{UrlApi}?item={cookie}&item2={gid}", content);
            await OnGetAsync();
			return Page();
		}

		public async Task<IActionResult> OnPostAddCartAsync(string gid)
		{
			var cookie = Request.Cookies["Username"];
			await OnGetAsync();
			return Page();
		}
	}
}
