using Microsoft.EntityFrameworkCore;
using Models;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataAccess.DAOs
{
    public class AuthenticationDAO
    {
        private readonly MyDbContext _context = new MyDbContext();

        public async Task<Profile> GetByUsername(string username)
        {
            var item = await _context.Profiles.Include(g => g.GidsNavigation).ThenInclude(c => c.Cids).FirstOrDefaultAsync(c => c.Username == username);
            if (item == null)
            {
                return null;
            }
            return item;
        }
        public async Task<bool> Register(string username, string password, string email, string type)
        {
            try
            {
                var item = await _context.Profiles.FirstOrDefaultAsync(c => c.Username == username || c.Email == email);
                if (item != null)
                {
                    return false;
                }

                var temp = new Profile();
                string randomString = "";
                do
                {
                    RandomCode randomStringGenerator = new RandomCode();
                    randomString = randomStringGenerator.GenerateRandomString(6);
                    temp = await _context.Profiles.FirstOrDefaultAsync(c => c.Token == randomString);
                }
                while (temp != null);
                Profile profile = new Profile();
                profile.Username = username.Trim();
                profile.Password = GetMd5(password.Trim());
                profile.Email = email.Trim();
                profile.Money = 0;
                profile.Type = type;
                profile.Status = "Confirm";
                profile.Date = DateTime.Now;
                profile.Token = randomString;
                _context.Profiles.Add(profile);
                _context.SaveChanges();
                return true;

            }
            catch
            {
                return false;
            }

        }
        public async Task<bool> RegisterGoogle(string username, string password, string email, string type)
        {
            try
            {
                string tempName = username.Split('@')[0];
                RandomCode randomStringGenerator = new RandomCode();
                string userString = "";
                var item = await _context.Profiles.FirstOrDefaultAsync(c => c.Username == tempName);
                if (item != null)
                {
                    do
                    {
                        userString = randomStringGenerator.GenerateRandomString(6);
                        tempName = "Guest" + userString;
                        item = await _context.Profiles.FirstOrDefaultAsync(c => c.Username == tempName);
                    } while (item != null);
                }

                string randomString = "";

                randomString = randomStringGenerator.GenerateRandomString(20);

                Profile profile = new Profile();
                profile.Username = tempName.Trim();
                profile.Password = GetMd5(randomString.Trim());
                profile.Email = email.Trim();
                profile.Money = 0;
                profile.Type = type;
                profile.Status = "Enable";
                profile.Date = DateTime.Now;
                profile.Token = null;
                _context.Profiles.Add(profile);
                _context.SaveChanges();
                return true;

            }
            catch
            {
                return false;
            }

        }
        public async Task<Profile> Login(string username, string password)
        {
            var item = await _context.Profiles.FirstOrDefaultAsync(c => c.Username == username && c.Password == GetMd5(password));
            return item;
        }

        public Task<Profile> LoginAdmin(string username, string password)
        {
            var item = _context.Profiles.FirstOrDefaultAsync(c => c.Username == username && c.Password == GetMd5(password) && c.Type == "Admin");
            return item;
        }

        public static string GetMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                // Convert the input string to a byte array and compute the hash.
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to a hexadecimal string.
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }
        public async Task<bool> ResendOTP(string email)
        {
            var temp = await _context.Profiles.FirstOrDefaultAsync(f => f.Email == email);
            if (temp == null)
            {
                return false;
            }
            string code = null;
            var check = new Profile();
            RandomCode randomCode = new RandomCode();
            do
            {
                code = randomCode.GenerateRandomString(6);
                check = await _context.Profiles.FirstOrDefaultAsync(f => f.Token == code);
            }
            while (check != null);
            temp.Token = code;
            _context.SaveChanges();
            return true;
        }
        public async Task<Profile> GetByEmail(string email)
        {
            var item = await _context.Profiles.FirstOrDefaultAsync(m => m.Email == email);
            if (item == null)
            {
                return null;
            }
            return item;
        }
        public async Task<bool> ConfirmGoogle(string email)
        {
            try
            {
                var temp = await _context.Profiles.FirstOrDefaultAsync(c => c.Email == email);
                if (temp.Type == "Customer")
                {
                    temp.Status = "Enable";
                }
                if (temp.Type == "Seller")
                {
                    temp.Status = "Waiting";
                }
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task SendOTP(string Email) {
            var profile = await GetByEmail(Email);
            SendEmail sendEmail = new SendEmail();
            await sendEmail.SendEmailAsync(profile.Email, "Confirm code your account", profile.Token);
        }
        public async Task<bool> CheckOTP(string email, string otp, string type)
        {
            var temp = await _context.Profiles.FirstOrDefaultAsync(f => f.Email == email && f.Token == otp);
            if (temp == null) return false;
            if (type == "Register")
            {
                if (temp.Type == "Seller" && temp.Status == "Confirm")
                {
                    temp.Status = "Waiting";
                    temp.Token = null;
                    _context.SaveChanges();
                }
                if (temp.Type == "Customer" && temp.Status == "Confirm")
                {
                    temp.Status = "Enable";
                    temp.Token = null;
                    _context.SaveChanges();
                }
            }
            if (type == "ResetPass")
            {
                temp.Token = null;
                _context.SaveChanges();
            }

            return true;
        }
        public async Task<bool> ChangePassword(string username, string password)
        {
            try
            {
                var temp = await _context.Profiles.FirstOrDefaultAsync(f => f.Username == username);
                temp.Password = GetMd5(password);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
