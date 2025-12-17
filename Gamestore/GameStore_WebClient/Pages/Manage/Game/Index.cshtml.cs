using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Models;
using Models.Models;
using System.Net.Http;
using System;
using System.Net.Http.Headers;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BussinessLogic.Service;
using BussinessLogic.Services;
using Microsoft.EntityFrameworkCore;

namespace GameStore_WebClient.Pages.Manage.Game
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient client = null;
        private string UrlApi = "";
        private readonly ISellerService _sellerService;

        public IndexModel(ISellerService sellerService)
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            UrlApi = "http://localhost:9000/apigateway/ManageGames";
            _sellerService = sellerService;
        }

        [BindProperty]
        public IEnumerable<Models.Models.Game> Games { get; set; }
        [BindProperty]
        public IEnumerable<Category> Categories { get; set; }
        [BindProperty]
        public Models.Models.Game _Game { get; set; }
        [BindProperty]
        public Category _Category { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var cookie = Request.Cookies["Username"];
            Games = await _sellerService.GetMyGames(cookie); 
            HttpResponseMessage response = await client.GetAsync(UrlApi + "/all");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Categories = JsonSerializer.Deserialize<IEnumerable<Category>>(strData, options);
            return Page();
        }

        public async Task<IActionResult> OnGetDelete(string id)
        {
            HttpResponseMessage response = await client.DeleteAsync(UrlApi + $"{id}");
            return RedirectToPage();
        }
    }
}
