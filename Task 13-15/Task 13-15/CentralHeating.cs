using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentLibrary
{
    public class CentralHeating : Apartment
    {
        public double Area { get; set; }

        public CentralHeating(
            int number,
            string ownerName,
            string phoneNumber,
            double coldWater,
            double hotWater,
            ElectricityMeterType type,
            double[] readings,
            double area)
            : base(number, ownerName, phoneNumber,
                   coldWater, hotWater,
                   type, readings)
        {
            Area = area;
        }

        public override string[] GetInfo()
        {
            var info = base.GetInfo();

            info[1] += $", Площадь: {Area} кв.м";

            return info;
        }
    }
}
