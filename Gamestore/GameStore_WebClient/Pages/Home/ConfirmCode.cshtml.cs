using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using static System.Net.WebRequestMethods;
using Models.Models;
using DataAccess.DAOs;

namespace GameStore_WebClient.Pages.Home
{
    public class ConfirmCodeModel : PageModel
    {
        private readonly HttpClient client = null;
        private string AuthenticationAPI = "";

        [BindProperty]
        public string code { get; set; }

        public ConfirmCodeModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            AuthenticationAPI = "http://localhost:9000/apigateway/Authentication";
        }
        private async Task<bool> CheckOTP(string email, string code, string type)
        {
            var otpData = new
            {
                email = email,
                code = code,
                type = type
            };

            // Chuyển dữ liệu thành JSON
            var json = JsonSerializer.Serialize(otpData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync($"{AuthenticationAPI}/CheckOTP", content);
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

        public async Task<IActionResult> OnPostConfirmCode()
        {
            var email = HttpContext.Session.GetString("SessionEmail");
            var type = HttpContext.Session.GetString("SessionType");
            var expert = HttpContext.Session.GetString("SessionExpiry");
            if (email != null && type != null && expert != null)
            {
                if (DateTime.UtcNow > DateTime.Parse(expert))
                {
                    return new JsonResult(new { message = "Session expired. Please Resend code." });
                }
                var temp = await GetByEmail(email);
                if (temp != null)
                {
                    var check = await CheckOTP(email, code, type);
                    if (check == true && type == "ResetPass")
                    {
                        HttpContext.Session.Clear();
                        HttpContext.Session.SetString("NameReset", temp.Username);
                        return new JsonResult(new { redirect = Url.Page("/Home/ResetPass") });
                    }
                    if (check == true)
                    {
                        HttpContext.Session.Clear();
                        TempData["SuccessMessage"] = "Your account confirm success!";
                        return new JsonResult(new { redirect = Url.Page("/Home/Success") });
                    }
                    else
                    {
                        return new JsonResult(new { message = "OTP is inccorect!" });
                    }
                }


            }
            return new JsonResult(new { message = "Please login and confirm" });


        }

        public async Task<IActionResult> OnPostResend()
        {
            var email = HttpContext.Session.GetString("SessionEmail");
            var type = HttpContext.Session.GetString("SessionType");
            var expert = HttpContext.Session.GetString("SessionExpiry");

            if (email != null && type != null && expert != null)
            {
                var check = await ResendOTP(email);
                if (check == true)
                {
                    var profile = await GetByEmail(email);
                    SendEmail sendEmail = new SendEmail();
                    if (type == "Register")
                    {
                        await sendEmail.SendEmailAsync(profile.Email, "Confirm code your account", profile.Token);
                    }
                    if (type == "ResetPass")
                    {
                        await sendEmail.SendEmailAsync(profile.Email, "Confirm code your account", profile.Token);
                    }

                    HttpContext.Session.SetString("SessionEmail", email);
                    var expirationTime = DateTime.UtcNow.AddSeconds(60);
                    HttpContext.Session.SetString("SessionExpiry", expirationTime.ToString());
                    HttpContext.Session.SetString("SessionType", type);

                    return new JsonResult(new { message = "Send OTP to your mail!" });
                }
                else
                {
                    return new JsonResult(new { message = "Please login and confirm" });
                }

            }
            return new JsonResult(new { message = "Please login and confirm" });
        }
    }
}
