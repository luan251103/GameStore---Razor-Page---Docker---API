using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

namespace GameStore_WebClient.Pages.Home
{
    public class ResetPassModel : PageModel
    {
        private readonly HttpClient client = null;
        private string AuthenticationAPI = "";
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Password must be between 5 and 15 characters.")]
        public string newPass { get; set; }
        [BindProperty]
        [Compare("newPass", ErrorMessage = "ConfirmPass do not match.")]
        public string confirmPass { get; set; }

        public ResetPassModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            AuthenticationAPI = "http://localhost:9000/apigateway/Authentication";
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

            HttpResponseMessage response = await client.PutAsync($"{AuthenticationAPI}/ChangePassword", content);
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
        public async Task<IActionResult> OnGet()
        {
            var username = HttpContext.Session.GetString("NameReset");
            if (username == null) {
                return RedirectToPage("/Home/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            var username = HttpContext.Session.GetString("NameReset");
            var check = await ChangePassword(username, newPass);
            if (check == true)
            {
                HttpContext.Session.Clear();
                SuccessMessage = "ResetPass is Successfully!!";
                TempData["SuccessMessage"] = "ChangePassword Successfull!";
                return RedirectToPage("/Home/Success");
            }
            else
            {
                ErrorMessage = "ResetPass is Failed!!";
                return Page();
            }

        }
    }
}
