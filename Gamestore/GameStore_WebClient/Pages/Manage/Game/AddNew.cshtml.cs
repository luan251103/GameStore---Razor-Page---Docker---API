using BussinessLogic.Interfaces;
using BussinessLogic.Services;
using GameStore_WebClient.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Models;
using Models.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Manage.Game
{
    public class AddNewModel : PageModel
    {
        private readonly HttpClient client = null;
        private string UrlApi = "";

        public AddNewModel()
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            UrlApi = "http://localhost:9000/apigateway/ManageGames";
        }

        [BindProperty]
        public IEnumerable<Category> Categories { get; set; }
        [BindProperty]
        public Models.Models.Game _Game { get; set; }
        [BindProperty]
        public string cidList { get; set; }
		[BindProperty]
		public IFormFile Image { get; set; }
        [BindProperty]
        public IFormFile FileDownload { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            HttpResponseMessage response = await client.GetAsync(UrlApi + "/all");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Categories = JsonSerializer.Deserialize<IEnumerable<Category>>(strData, options);
            return Page();
		}

        public async Task<IActionResult> OnPostCreate()
        {
            if (Image != null && Image.Length > 0 && FileDownload != null && FileDownload.Length > 0 )
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/img", Image.FileName);
                _Game.Picture = Image.FileName;
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Image.CopyToAsync(stream);
                }

                var filePathDownload = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/file", FileDownload.FileName);
                _Game.DownloadFile = FileDownload.FileName;
                using (var stream = new FileStream(filePathDownload, FileMode.Create))
                {
                    await FileDownload.CopyToAsync(stream);
                }
            }
            _Game.SellerName = Request.Cookies["Username"];
            _Game.Status = "Waiting";
            List<string> list = new List<string>(cidList.Split(','));
            var addG = new EditAddGameRequest
            {
                Id = _Game.Gid,
                GameName = _Game.GameName,
                Price = _Game.Price,
                Picture = _Game.Picture,
                Date = _Game.Date,
                UpdateDate = _Game.UpdateDate,
                Description = _Game.Description,
                Configuration = _Game.Configuration,
                SellerName = _Game.SellerName,
                Status = _Game.Status,
                DownloadFile = _Game.DownloadFile,
                Item2 = list
            };
            string jsonContent = JsonSerializer.Serialize(addG);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(UrlApi, content);
            return RedirectToPage("./Index");
        }
    }
}
