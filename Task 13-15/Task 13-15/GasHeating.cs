using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentLibrary
{
    public class GasHeating : Apartment
    {
        public double GasMeter { get; set; }

        public GasHeating(
            int number,
            string ownerName,
            string phoneNumber,
            double coldWater,
            double hotWater,
            ElectricityMeterType type,
            double[] readings,
            double gasMeter)
            : base(number, ownerName, phoneNumber,
                   coldWater, hotWater,
                   type, readings)
        {
            GasMeter = gasMeter;
        }

        public override string[] GetInfo()
        {
            var info = base.GetInfo();

            info[1] += $", Газ: {GasMeter}";

            return info;
        }
    }
}

