using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Models;
using Models.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Models.ViewModel;

namespace GameStore_WebClient.Pages.Customer
{
    public class ProfileModel : PageModel
    {
        [BindProperty]
        public Profile Profile { get; set; }

        [BindProperty]
        public int count { get; set; }
        [BindProperty]

        public string Username { get; set; }

        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Password must be between 5 and 15 characters.")]

        public string newPassword { get; set; }
        [Compare("newPassword", ErrorMessage = "Passwords do not match.")]

        public string confirmPassword { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage1 { get; set; }
        public string SuccessMessage1 { get; set; }

        private readonly HttpClient client = null;
        private string InformationProfileAPI = "";
        public ProfileModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            InformationProfileAPI = "http://localhost:9000/apigateway/InformationProfile";
        }
        private async Task<Profile> GetByUsername(string userame)
        {
            HttpResponseMessage response = await client.GetAsync($"{InformationProfileAPI}/GetByUsername?username={(userame)}");

            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Profile profile;

            if (strData != "")
            {
                profile = JsonSerializer.Deserialize<Profile>(strData, options);
                return profile;
            }


            return null;
        }
        private async Task<bool> ChangePassword(string username, string password)
        {
            var otpData = new
            {
                username = username,
                password = password
            };

            // Chuyển dữ liệu thành JSON
            var json = JsonSerializer.Serialize(otpData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync($"{InformationProfileAPI}/ChangePassword", content);
            string result = await response.Content.ReadAsStringAsync();


            try
            {
                if (bool.TryParse(result, out bool isValid))
                {
                    return isValid;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        private async Task<IEnumerable<Models.ViewModel.Purchase>> GetCountLibrary(string username)
        {
            HttpResponseMessage response = await client.GetAsync($"{InformationProfileAPI}/GetCountLibrary?username={username}");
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
        private async Task<bool> ChangeInformation(string username, string fullname, string gender, DateTime? birthDate)
        {
            var otpData = new
            {
                username = username,
                fullname = fullname,
                gender = gender,
                birthDate = birthDate
            };

            // Chuyển dữ liệu thành JSON
            var json = JsonSerializer.Serialize(otpData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync($"{InformationProfileAPI}/ChangeInformation", content);
            string result = await response.Content.ReadAsStringAsync();


            try
            {
                if (bool.TryParse(result, out bool isValid))
                {
                    return isValid;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }


        public async Task OnGetAsync()
        {

            if (Request.Cookies.ContainsKey("Username"))
            {
                Username = Request.Cookies["Username"];
            }
            if (Username == null)
            {
                RedirectToPage("/Home/Index");
            }
            Profile = await GetByUsername(Username);
            var countTemp = await GetCountLibrary(Username);
            if (countTemp == null)
            {
                count = 0;
            }
            else
            {
                count = countTemp.Count();
            }

        }

        public async Task<IActionResult> OnPostChangePassword()
        {
            if (Request.Cookies.ContainsKey("Username"))
            {
                Username = Request.Cookies["Username"];
            }
            var check = await ChangePassword(Username, newPassword);
            if (check == true)
            {
                SuccessMessage = "Change Password is Successfully!!";
                await OnGetAsync();
                return Page();
            }
            else
            {
                ErrorMessage = "Change Password is Failed!!";
                await OnGetAsync();
                return Page();
            }
        }
        public async Task<IActionResult> OnPostChangeInformation()
        {
            ModelState.Remove(nameof(newPassword));
            var check = await ChangeInformation(Profile.Username, Profile.Fullname, Profile.Gender, Profile.Birthday);
            if (check == true)
            {
                SuccessMessage1 = "Change Information is Successfully!!";
                await OnGetAsync();

                return Page();
            }
            else
            {
                ErrorMessage1 = "Change Information is Failed!!";
                await OnGetAsync();

                return Page();

            }
        }
    }
}
