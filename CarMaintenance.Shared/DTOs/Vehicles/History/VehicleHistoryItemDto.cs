namespace CarMaintenance.Shared.DTOs.Vehicles.History
{
    public class VehicleHistoryItemDto
    {
        public int BookingId { get; set; }
        public string BookingNumber { get; set; } = null!;
        public DateTime ScheduledDate { get; set; }
        public string Status { get; set; } = null!;
        public decimal TotalCost { get; set; }
        public string? TechnicianName { get; set; }
        public List<string> Services { get; set; } = new();
    }
}
