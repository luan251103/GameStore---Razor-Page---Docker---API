namespace Rate_API.DTO
{
    public class UpdateFeedbackRequest
    {
        public string Username { get; set; } = null!;

        public string Gid { get; set; } = null!;

        public string Feedback1 { get; set; } = null!;

        public int Rate { get; set; }

        public string Status { get; set; } = null!;

        public DateTime Date { get; set; }
    }
}
