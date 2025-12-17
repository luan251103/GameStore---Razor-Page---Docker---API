using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.Google;
using Models.Models;
using System.Text.Json;
using System.Text;
using DataAccess.DAOs;

namespace GameStore_WebClient.Pages.Home
{
    public class LoginModel : PageModel
    {
        private readonly HttpClient client = null;
        private string AuthenticationAPI = "";
        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Username must be between 5 and 15 characters.")]

        public string username { get; set; }
        [BindProperty]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Password must be between 5 and 15 characters.")]
        public string password { get; set; }
        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public LoginModel() // Inject IProfileService qua constructor
        {
            client = new HttpClient();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            AuthenticationAPI = "http://localhost:9000/apigateway/Authentication";
        }
        private async Task<Profile> Login(string username, string password)
        {

            HttpResponseMessage response = await client.GetAsync($"{AuthenticationAPI}/Login?username={username}&password={password}");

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
        private async Task<bool> RegisterGoogle(string username, string password, string email, string type)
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

            HttpResponseMessage response = await client.PostAsync($"{AuthenticationAPI}/RegisterGoogle", content);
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
        private async Task<bool> ConfirmGoogle(string email)
        {
            var json = JsonSerializer.Serialize(new { Email = email });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync($"{AuthenticationAPI}/ConfirmGoogle", content);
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
            var temp = await Login(username, password);
            if (temp == null)
            {
                ErrorMessage = "Username or Password is Wrong!";
                return Page();
            }
            if (temp.Status == "Confirm")
            {
                var check = await ResendOTP(temp.Email);
                if (check == true)
                {
                    var profile = await GetByEmail(temp.Email);
                    SendEmail sendEmail = new SendEmail();
                    await sendEmail.SendEmailAsync(profile.Email, "Confirm code your account", profile.Token);

                    HttpContext.Session.SetString("SessionEmail", temp.Email);
                    var expirationTime = DateTime.UtcNow.AddSeconds(60);
                    HttpContext.Session.SetString("SessionExpiry", expirationTime.ToString());
                    HttpContext.Session.SetString("SessionType", "Register");

                    return RedirectToPage("/Home/ConfirmCode");
                }
            }
            if (temp.Status == "Disable")
            {
                ErrorMessage = "Your Account is Disable!";
                return Page();
            }
            if (temp.Status == "Waiting")
            {
                ErrorMessage = "Your Account is Waiting Accept!";
                return Page();
            }
            ErrorMessage = temp.Username;
            // If login succeeds, store user information in the session
            HttpContext.Session.SetString("Username", temp.Username);



            // Optionally, store user information in cookies
            CookieOptions cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7), // Set cookie to expire in 7 days
                HttpOnly = true, // Prevents client-side JavaScript from accessing the cookie
                Secure = true // Ensures cookie is sent only over HTTPS
            };

            // Store the username in a cookie
            Response.Cookies.Append("Username", temp.Username, cookieOptions);
            Response.Cookies.Append("Money", temp.Money.ToString(), cookieOptions);

            if (temp.Type == "Seller" && temp.Status == "Enable")
            {
                Response.Cookies.Append("SellerName", temp.Username, cookieOptions);
            }
            if (temp.Type == "Admin" && temp.Status == "Enable")
            {
                Response.Cookies.Append("AdminName", temp.Username, cookieOptions);
            }
            return RedirectToPage("/Home/Index");

        }
        public async Task OnPostLoginWithGoogle()
        {
            await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme, new AuthenticationProperties()
            {
                RedirectUri = Url.Page("Login", "GoogleRespone")// Points to GoogleRespone handler
            });
        }
        public async Task<IActionResult> OnGetGoogleResponeAsync()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var claim = result.Principal.Identities.FirstOrDefault().Claims;

            // Tìm `claim` có `Type` là email
            string email = claim.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            CookieOptions cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7), // Set cookie to expire in 7 days
                HttpOnly = true, // Prevents client-side JavaScript from accessing the cookie
                Secure = true // Ensures cookie is sent only over HTTPS
            };


            var temp = await GetByEmail(email);

            if (temp == null)
            {
                var check = await RegisterGoogle(email, email, email, "Customer");
                var profile = await GetByEmail(email);
                Response.Cookies.Append("Username", profile.Username, cookieOptions);
                Response.Cookies.Append("Money", profile.Money.ToString(), cookieOptions);
                return RedirectToPage("/Home/Index");
            }
            else
            {
                if (temp.Status == "Confirm")
                {
                    var confirm = await ConfirmGoogle(email);
                }
                var profile = await GetByEmail(email);
                if (profile.Status == "Waiting")
                {
                    SuccessMessage = "Your Account Confirm Success, Please Waiting Admin Accept!";
                    return Page();
                }
                if (temp.Status == "Disable")
                {
                    ErrorMessage = "Your Account is Disable!";
                    return Page();
                }
                Response.Cookies.Append("Username", temp.Username, cookieOptions);
                Response.Cookies.Append("Money", temp.Money.ToString(), cookieOptions);
                if (temp.Type == "Seller" && temp.Status == "Enable")
                {
                    Response.Cookies.Append("SellerName", temp.Username, cookieOptions);
                }
                if (temp.Type == "Admin" && temp.Status == "Enable")
                {
                    Response.Cookies.Append("AdminName", temp.Username, cookieOptions);
                }
                return RedirectToPage("/Home/Index");
            }

        }

    }
}
