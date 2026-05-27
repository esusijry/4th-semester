namespace ApartmentLibrary.UnitTests
{
    [TestFixture]
    public class CentralHeatingUnitTests
    {
        [Test]
        public void ConstructorTest()
        {
            var apartment = GetTestApartment();

            Assert.That(apartment.Area, Is.EqualTo(75));
        }

        [Test]
        public void GetInfo_CentralHeating_TwoStringInfo()
        {
            var apartment = GetTestApartment();

            var lines = new[]
            {
                "Квартира 1, Петр Петров",
                "Телефон: 54321, ХВС: 80, ГВС: 40, Эл-во: 150, Площадь: 75 кв.м"
            };

            var info = apartment.GetInfo();

            Assert.That(info.Length, Is.EqualTo(2));

            for (var i = 0; i < info.Length; i++)
                Assert.That(info[i], Is.EqualTo(lines[i]));
        }

        private CentralHeating GetTestApartment()
        {
            return new CentralHeating(
                1,
                "Петр Петров",
                "54321",
                80,
                40,
                ElectricityMeterType.SingleTariff,
                new double[] { 150 },
                75);
        }
    }
}

