using BussinessLogic.Interfaces;
using DataAccess.DAOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace WebApp.Pages.Game
{
    public class CategoryListModel : PageModel
    {
        private readonly HttpClient client = null;
        private string GameInfoApiUrl = "";

        [BindProperty]
        public IEnumerable<Models.Models.Game> GamesList { get; set; }
        public IEnumerable<Models.Models.Category> CategoryList { get; set; }

        public CategoryListModel()
        {
            client = new HttpClient();
            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }

        public async Task OnGetAsync()
        {
            HttpResponseMessage categoryResponse = await client.GetAsync("http://localhost:9000/apigateway/Category/GetAllCategories");
            if (categoryResponse.IsSuccessStatusCode)
            {
                string categoryData = await categoryResponse.Content.ReadAsStringAsync();
                CategoryList = JsonConvert.DeserializeObject<IEnumerable<Models.Models.Category>>(categoryData);
            }
            else
            {
                CategoryList = new List<Models.Models.Category>();
            }

            HttpResponseMessage gameResponse = await client.GetAsync("http://localhost:9000/apigateway/GameInfo/GetAllGames");
            if (gameResponse.IsSuccessStatusCode)
            {
                string gameData = await gameResponse.Content.ReadAsStringAsync();
                GamesList = JsonConvert.DeserializeObject<IEnumerable<Models.Models.Game>>(gameData);
            }
            else
            {
                GamesList = new List<Models.Models.Game>();
            }
        }
    }
}
