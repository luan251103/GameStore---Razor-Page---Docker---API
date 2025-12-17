namespace RevenueManagement_API.DTO
{
    public class GameRevenueDTO
    {
        public string ID { get; set; }
        public DateTime Date { get; set; }
        public string CusName { get; set; }
        public long GamePrice { get; set; }
        public long SellerPlusMoney { get; set; }
    }
}
