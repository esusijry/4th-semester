namespace ApartmentLibrary.UnitTests
{
    [TestFixture]
    public class GasHeatingUnitTests
    {
        [Test]
        public void ConstructorTest()
        {
            var apartment = GetTestApartment();

            Assert.That(apartment.GasMeter, Is.EqualTo(300));
        }

        [Test]
        public void GetInfo_GasHeating_TwoStringInfo()
        {
            var apartment = GetTestApartment();

            var lines = new[]
            {
                "Квартира 2, Алексей Смирнов",
                "Телефон: 77777, ХВС: 90, ГВС: 45, День: 200, Ночь: 150, Газ: 300"
            };

            var info = apartment.GetInfo();

            Assert.That(info.Length, Is.EqualTo(2));

            for (var i = 0; i < info.Length; i++)
                Assert.That(info[i], Is.EqualTo(lines[i]));
        }

        private GasHeating GetTestApartment()
        {
            return new GasHeating(
                2,
                "Алексей Смирнов",
                "77777",
                90,
                45,
                ElectricityMeterType.DualTariff,
                new double[] { 200, 150 },
                300);
        }
    }
}

