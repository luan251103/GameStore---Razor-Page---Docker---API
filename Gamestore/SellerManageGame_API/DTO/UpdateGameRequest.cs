namespace SellerManageGame_API.DTO
{
    public class UpdateGameRequest
    {
        public string Id { get; set; }
        public string GameName { get; set; } = null!;

        public long Price { get; set; }

        public string Picture { get; set; } = null!;

        public DateTime Date { get; set; }

        public DateTime? UpdateDate { get; set; }

        public string Description { get; set; } = null!;

        public string Configuration { get; set; } = null!;

        public string SellerName { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string DownloadFile { get; set; } = null!;
        public List<string> Item2 { get; set; }
    }
}
