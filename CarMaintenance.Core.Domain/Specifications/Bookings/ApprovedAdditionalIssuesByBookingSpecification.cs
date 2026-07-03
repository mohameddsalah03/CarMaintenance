using CarMaintenance.Core.Domain.Models.Data.Enums;

namespace CarMaintenance.Core.Domain.Specifications.Bookings
{
    public class ApprovedAdditionalIssuesByBookingSpecification
        : BaseSpecifications<AdditionalIssue, int>
    {
        public ApprovedAdditionalIssuesByBookingSpecification(int bookingId)
            : base(ai => ai.BookingId == bookingId &&ai.Status == AdditionalIssueStatus.Approved)
        {
            AddOrderBy(ai => ai.CreatedAt);
        }
    }
}