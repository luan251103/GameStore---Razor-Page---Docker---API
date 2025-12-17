using BussinessLogic.Interfaces;
using GameStore_WebClient.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Models;
using Models.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace GameStore_WebClient.Pages.Manage.Game
{
    public class EditModel : PageModel
    {
        private readonly HttpClient client = null;
        private string UrlApi = "";

        public EditModel()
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
        public List<Category> checker { get; set; }
        [BindProperty]
        public IFormFile Image { get; set; }
        [BindProperty]
        public IFormFile FileDownload { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            HttpResponseMessage response = await client.GetAsync(UrlApi + "/all");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Categories = JsonSerializer.Deserialize<IEnumerable<Category>>(strData, options);

            HttpResponseMessage response2 = await client.GetAsync(UrlApi + $"/{id}");
            string strData2 = await response2.Content.ReadAsStringAsync();

            var options2 = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            _Game = JsonSerializer.Deserialize<Models.Models.Game>(strData2, options);

            HttpResponseMessage response3 = await client.GetAsync(UrlApi + $"?item={_Game.Gid}");
            string strData3 = await response3.Content.ReadAsStringAsync();

            var options3 = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            checker = JsonSerializer.Deserialize<List<Category>>(strData3, options);
            return Page();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            HttpResponseMessage response = await client.GetAsync(UrlApi + $"/{_Game.Gid}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var game =  JsonSerializer.Deserialize<Models.Models.Game>(strData, options);
            if (Image != null && Image.Length > 0)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/img", Image.FileName);
                _Game.Picture = Image.FileName;
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Image.CopyToAsync(stream);
                }
            }
            else
            {
                _Game.Picture = game.Picture;
            }

            if (FileDownload != null && FileDownload.Length > 0)
            {
                var filePathDownload = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/file", FileDownload.FileName);
                _Game.DownloadFile = FileDownload.FileName;
                using (var stream = new FileStream(filePathDownload, FileMode.Create))
                {
                    await FileDownload.CopyToAsync(stream);
                }
            }
            else
            {
                _Game.DownloadFile = game.DownloadFile;
            }
            _Game.SellerName = game.SellerName;
            _Game.Status = game.Status;
            _Game.Date = game.Date;
            _Game.UpdateDate = null;
            List<string> list = new List<string>(cidList.Split(','));

            var editG = new EditAddGameRequest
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

            string jsonData = JsonSerializer.Serialize(editG);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response2 = await client.PutAsync(UrlApi, content);
            return RedirectToPage("./Index");
        }
    }
}
