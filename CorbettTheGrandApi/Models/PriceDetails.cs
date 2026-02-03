namespace CorbettTheGrandApi.Models
{
    public class PriceDetails
    {
        public int? ID { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public decimal RoomPrice { get; set; }
        public int IsActive { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
