namespace CarMaintenance.Shared.DTOs.Vehicles.History
{
    public class VehicleHistoryDto
    {
        public int VehicleId { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string PlateNumber { get; set; } = null!;
        public DateTime? LastMaintenanceDate { get; set; }

        public int TotalVisits { get; set; }
        public decimal TotalSpent { get; set; }

        public List<VehicleHistoryItemDto> History { get; set; } = [];
    }
}
