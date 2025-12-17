namespace Authentication_API.Models
{
    public class CheckOTP
    {
        public string email { get; set; }
        public string code { get; set; }
        public string type { get; set; }
    }
}
