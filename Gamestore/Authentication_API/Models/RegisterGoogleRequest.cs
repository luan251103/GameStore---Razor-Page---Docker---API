namespace Authentication_API.Models
{
    public class RegisterGoogleRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
    }
}
