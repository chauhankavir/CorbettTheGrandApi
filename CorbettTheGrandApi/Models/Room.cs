namespace CorbettTheGrandApi.Models
{
    public class Room
    {
        public int? ID { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string RoomDescription { get; set; } = string.Empty;
        public int RoomCapacity { get; set; }
        public int RoomFacility { get; set; }
        public int IsActive { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
