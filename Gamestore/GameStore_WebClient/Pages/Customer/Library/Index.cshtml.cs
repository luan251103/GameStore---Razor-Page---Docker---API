using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Models;
using Models.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;

namespace GameStore_WebClient.Pages.Customer.Library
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
            UrlApi = "http://localhost:9000/apigateway/Library";
        }

		[BindProperty]
		public IEnumerable<Models.Models.Game> Games { get; set; }
		[BindProperty]
		public Profile Profile { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{
			var cookie = Request.Cookies["Username"];
            HttpResponseMessage response = await client.GetAsync(UrlApi + $"?item={cookie}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Games = JsonSerializer.Deserialize<IEnumerable<Models.Models.Game>>(strData, options);
            return Page();
		}
		public async Task<IActionResult> OnPostDownloadFileAsync(string fileName)
		{
			var cookie = Request.Cookies["Username"];
			var filePath = Path.Combine("wwwroot/upload/file", fileName);/*
			var profile = await _profileService.GetProfileByUsername(cookie);
			Profile = profile;
			Games = await _profileService.GetUserLibraryAsync(profile);*/

			// Kiểm tra xem tệp có tồn tại không
			if (!System.IO.File.Exists(filePath))
			{
				ModelState.AddModelError(string.Empty, "Tệp không tồn tại.");
				return Page();
			}

			// Đọc dữ liệu tệp
			var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

			// Trả về FileResult để tải xuống tệp
			return File(fileBytes, "application/octet-stream", fileName);
		}
	}
}
