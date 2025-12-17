using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Models.Models;
using DataAccess.DAOs;

namespace GameStore_WebClient.Pages.Home
{
    public class RegisterSellerModel : PageModel
    {
        private readonly HttpClient client = null;
        private string AuthenticationAPI = "";
        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }


        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Username must be between 5 and 15 characters.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]+$", ErrorMessage = "Username must contain both words and numbers. Dont have special word!")]
        public string username { get; set; }
        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Password must be between 5 and 15 characters.")]
        public string password { get; set; }
        [BindProperty]
        [Compare("password", ErrorMessage = "ConfirmPass do not match.")]
        public string confirmPass { get; set; }
        [BindProperty]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string email { get; set; }

        public RegisterSellerModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            AuthenticationAPI = "http://localhost:9000/apigateway/Authentication";
        }
        private async Task<bool> Register(string username, string password, string email, string type)
        {
            var registerData = new
            {
                username = username?.Trim(),
                password = password?.Trim(),
                email = email?.Trim(),
                type = type?.Trim()
            };

            var json = JsonSerializer.Serialize(registerData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync($"{AuthenticationAPI}/Register", content);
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
        private async Task<Profile> GetByUsername(string userame)
        {
            HttpResponseMessage response = await client.GetAsync($"{AuthenticationAPI}/GetByUsername?username={(userame)}");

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
        public void OnGet()
        {

        }
        public async Task<IActionResult> OnPost()
        {
            var item = await Register(username, password, email, "Seller");
            if (item == false)
            {
                ErrorMessage = "Email or Username is exist!";
                return Page();

            }
            var profile = await GetByUsername(username);
            SendEmail sendEmail = new SendEmail();
            await sendEmail.SendEmailAsync(profile.Email, "Confirm code your account", profile.Token);

            HttpContext.Session.SetString("SessionEmail", profile.Email);
            var expirationTime = DateTime.UtcNow.AddSeconds(60);
            HttpContext.Session.SetString("SessionExpiry", expirationTime.ToString());
            HttpContext.Session.SetString("SessionType", "Register");


            SuccessMessage = "Register Successfull || Pleaser into your mail and confirm";
            return RedirectToPage("/Home/ConfirmCode");

        }
    }
}
