using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DataAccess.DAOs;


namespace GameStore_WebClient.Pages.Home
{
    public class ForgetPasswordModel : PageModel
    {
        private readonly HttpClient client = null;
        private string AuthenticationAPI = ""; public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        [BindProperty]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string email { get; set; }

        public ForgetPasswordModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            AuthenticationAPI = "http://localhost:9000/apigateway/Authentication";
        }
        private async Task<Profile> GetByEmail(string email)
        {
            HttpResponseMessage response = await client.GetAsync($"{AuthenticationAPI}/GetByEmail?email={(email)}");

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
        private async Task<bool> ResendOTP(string email)
        {
            var json = JsonSerializer.Serialize(new { Email = email });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync($"{AuthenticationAPI}/ResendOTP", content);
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
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {
            var profile = await GetByEmail(email);
            if (profile == null)
            {
                ErrorMessage = "Not found account reference your email!";
                return Page();
            }
            var check = await ResendOTP(profile.Email);
            if (check == true)
            {
                profile = await GetByEmail(email);
                SendEmail sendEmail = new SendEmail();
                await sendEmail.SendEmailAsync(profile.Email, "Confirm code ResetPassword", profile.Token);

                HttpContext.Session.SetString("SessionEmail", profile.Email);
                var expirationTime = DateTime.UtcNow.AddSeconds(60);
                HttpContext.Session.SetString("SessionExpiry", expirationTime.ToString());
                HttpContext.Session.SetString("SessionType", "ResetPass");

                return RedirectToPage("/Home/ConfirmCode");
            }
            else {
                ErrorMessage = "Send Mail Error!!!";
                return Page();
            }
        }
    }
}
