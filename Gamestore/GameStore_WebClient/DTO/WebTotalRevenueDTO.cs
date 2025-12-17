namespace RevenueManagement_API.DTO
{
    public class WebTotalRevenueDTO
    {
        public string ID { get; set; }
        public string GID { get; set; }
        public DateTime Date { get; set; }
        public long SellerMoney { get; set; }
        public long PlusMoney { get; set; }
    }
}
