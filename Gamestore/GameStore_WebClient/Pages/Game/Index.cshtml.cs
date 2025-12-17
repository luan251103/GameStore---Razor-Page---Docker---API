using BussinessLogic.Interfaces;
using BussinessLogic.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Repository.Interfaces;
using Repository.Repositories;
using System;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GameStore_WebClient.Pages.Game
{
    public class IndexModel : PageModel
    {
        private readonly IGameService _gameService;
        private readonly IRateService _rateService;
        private readonly IWishlistService _wlService;
        private readonly ICheckProfileGameService _checkProfileGameService;
        private readonly IGameService _gameService;


        private readonly HttpClient client = null;
        private string GameInfoApiUrl = "";

        public IndexModel(IRateService rateService, IWishlistService wlService, IGameService gameService)
        {
            _rateService = rateService;
            _wlService = wlService;
            _gameService = gameService;
            //_checkProfileGameService = checkProfileGameService;

            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            GameInfoApiUrl = "http://localhost:9000/apigateway/GameInfo";
        }

        [BindProperty]
        public Models.Models.Game viewedGame { get; set; }
        [BindProperty]
        public Models.Models.Feedback NewFeedback { get; set; }
        [BindProperty]
        public IEnumerable<Models.Models.Feedback> Feedbacks { get; set; }
        [BindProperty]
        public IEnumerable<Models.Models.Category> categories { get; set; }
        [BindProperty]
        public bool checkCart { get; set; } = false;
        public bool checkBuy { get; set; }
        public bool checkWishList { get; set; } = false;
        public bool checkLibrary { get; set; } = false;
        public bool checkFeedback { get; set; } = false;

        public async Task OnGetAsync(string id)
        {
            var user = Request.Cookies["Username"];

            if (user != null)
            {
                checkCart = await CheckLibrary(user, id);
            }

            viewedGame = await GetGameById(id);
            categories = await GetCategoriesByGameId(id);
            Feedbacks = await GetAllFeedbackByGID(id);
            NewFeedback = new Models.Models.Feedback
            {
                Gid = id
            };

            var profile = await GetProfileByUsername(user);
            if (profile != null)
            {
                checkWishList = profile.GidsNavigation.Any(g => g.Gid == id);


                var library = await GetUserLibrary(profile.Username);

                if (library.Any(g => g.Gid == viewedGame.Gid))
                {
                    checkLibrary = true;
                    if (Feedbacks.Any(u => u.Username == user))
                    {
                        checkFeedback = true;
                    }
                }
            }
        }

        /**
         * Kiểm tra game có trong library không
         */
        public async Task<bool> CheckLibrary(string user,  string id)
        {
            var response = await client.GetAsync($"{GameInfoApiUrl}/GetCheckLibrary?username={user}&gid={id}");
            if( response.IsSuccessStatusCode )
            {
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            return false;
        }

        /**
         * Lấy game theo id
         **/
        private async Task<Models.Models.Game> GetGameById(string id)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetGameByID/{id}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Models.Models.Game game;

            try
            {
                game = JsonSerializer.Deserialize<Models.Models.Game>(strData, options);
            }
            catch
            {
                game = new Models.Models.Game();
            }

            return game;
        }

        /**
         * Lấy danh sách category theo game id
         **/
        private async Task<IEnumerable<Models.Models.Category>> GetCategoriesByGameId(string id)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetCategoriesByGameID/{id}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.Models.Category> categoriesList;

            try
            {
                categoriesList = JsonSerializer.Deserialize<List<Models.Models.Category>>(strData, options);
            }
            catch
            {
                categoriesList = new List<Models.Models.Category>();
            }

            return categoriesList;
        }

        /**
         * Lấy danh sách feedback theo game id
         **/
        private async Task<IEnumerable<Models.Models.Feedback>> GetAllFeedbackByGID(string id)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetFeedbackByGameID/{id}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Models.Models.Feedback> feedbackList;

            try
            {
                feedbackList = JsonSerializer.Deserialize<List<Models.Models.Feedback>>(strData, options);
            }
            catch
            {
                feedbackList = new List<Models.Models.Feedback>();
            }

            return feedbackList;
        }

        /**
         * Lấy profile theo username
         **/
        private async Task<Models.Models.Profile> GetProfileByUsername(string username)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetProfileByUsername/{username}");
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Models.Models.Profile profile;

            try
            {
                profile = JsonSerializer.Deserialize<Models.Models.Profile>(strData, options);
            }
            catch
            {
                profile = new Models.Models.Profile();
            }

            return profile;
        }

        /**
         * Lấy danh sách game trong library theo username
         **/
        private async Task<IEnumerable<Models.Models.Game>> GetUserLibrary(string username)
        {
            HttpResponseMessage response = await client.GetAsync($"{GameInfoApiUrl}/GetUserLibraryByUsername/{username}");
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
        //public async Task<RedirectToPageResult> OnPostAsync(string id)
        //{
        //    var user = Request.Cookies["Username"];
        //    if (user == null)
        //    {
        //        return RedirectToPage("/Home/Login");
        //    }
        //    checkCart = await _gameService.CheckCart(user, id);
        //    if (!checkCart)
        //    {
        //        await _gameService.AddCard(id, user);
        //    }
        //    return RedirectToPage("/ShoppingCard/Index");
        //}
        public async Task<IActionResult> OnPostSubmitReview()
        {
            var cookie = Request.Cookies["Username"];
            if (cookie == null)
            {
                return RedirectToPage("/Home/Login");
            }
            await _rateService.AddFeedback(NewFeedback, cookie);
            return RedirectToPage(new { id = NewFeedback.Gid });
        }
        public async Task<RedirectToPageResult> OnPostAsync(string id)
        {
            var user = Request.Cookies["Username"];
           if (user == null)
           {
                return RedirectToPage("/Home/Login");
            }
            checkCart = await _gameService.CheckCart(user, id);
            if (!checkCart)
            {
                await _gameService.AddCard(id, user);
            }
            return RedirectToPage("/ShoppingCard/Index");
        }
        //public async Task<IActionResult> OnPostSubmitReview()
        //{
        //    var cookie = Request.Cookies["Username"];
        //    if (cookie == null)
        //    {
        //        return RedirectToPage("/Home/Login");
        //    }
        //    await _profileService.AddFeedbackAsync(NewFeedback, cookie);
        //    return RedirectToPage(new { id = NewFeedback.Gid });
        //}

        public async Task<IActionResult> OnPostAddWishlist(string gid)
        {
            var cookie = Request.Cookies["Username"];
            if (cookie == null)
            {
                return RedirectToPage("/Home/Login");
            }
            await _wlService.UpdateWishlist(cookie, gid);
            return RedirectToPage(new { id = NewFeedback.Gid });

        }
    }
}
