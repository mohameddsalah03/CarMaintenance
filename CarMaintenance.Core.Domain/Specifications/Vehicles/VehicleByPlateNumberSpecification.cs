using CarMaintenance.Core.Domain.Models.Data;

namespace CarMaintenance.Core.Domain.Specifications.Vehicles
{
    public class VehicleByPlateNumberSpecification : BaseSpecifications<Vehicle, int>
    {
        public VehicleByPlateNumberSpecification(string plateNumber)
            : base(v => v.PlateNumber == plateNumber)
        {
        }

        public VehicleByPlateNumberSpecification(string plateNumber, int excludeId) // بنشوف لو عربيه غير اللي هنعدل عليها موجود نفس رقم اللوحه لو اه ف متكملش 
            : base(v => v.PlateNumber == plateNumber && v.Id != excludeId)
        {
        }
    }
}