using CarMaintenance.Core.Domain.Models.Data;
using CarMaintenance.Core.Domain.Models.Data.Enums;

namespace CarMaintenance.Core.Domain.Specifications.Vehicles
{
    public class VehicleHistorySpecification : BaseSpecifications<Booking, int>
    {
        public VehicleHistorySpecification(int vehicleId, string userId)
            : base(b => b.VehicleId == vehicleId
                     && b.UserId == userId                       
                     && b.Status == BookingStatus.Completed)
        {
            Includes.Add(b => b.BookingServices);
            Includes.Add(b => b.AssignedTechnician!);

            AddThenInclude($"{nameof(Booking.BookingServices)}.{nameof(BookingService.Service)}");
            AddThenInclude($"{nameof(Booking.AssignedTechnician)}.{nameof(Technician.User)}");

            AddOrderByDesc(b => b.ScheduledDate);   // الأحدث أولاً
        }
    }
}