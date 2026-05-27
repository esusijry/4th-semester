namespace ApartmentLibrary.UnitTests
{
    [TestFixture]
    public class BuildingUnitTests
    {
        [Test]
        public void CompareToTest()
        {
            var ap1 = new Apartment(
                1, "Иван", "111",
                100, 50,
                ElectricityMeterType.SingleTariff,
                new double[] { 200 });

            var ap2 = new Apartment(
                5, "Петр", "222",
                90, 40,
                ElectricityMeterType.SingleTariff,
                new double[] { 150 });

            Assert.That(ap1.CompareTo(ap2), Is.LessThan(0));
        }

        [Test]
        public void SortTest()
        {
            var apartments = new List<Apartment>
            {
                new Apartment(5, "Петр", "222",
                    90, 40,
                    ElectricityMeterType.SingleTariff,
                    new double[] { 150 }),

                new Apartment(1, "Иван", "111",
                    100, 50,
                    ElectricityMeterType.SingleTariff,
                    new double[] { 200 })
            };

            apartments.Sort();

            Assert.That(apartments[0].Number, Is.EqualTo(1));
            Assert.That(apartments[1].Number, Is.EqualTo(5));
        }

        [Test]
        public void IEnumerableTest()
        {
            var apartments = new List<Apartment>
            {
                new Apartment(1, "Иван", "111",
                    100, 50,
                    ElectricityMeterType.SingleTariff,
                    new double[] { 200 }),

                new Apartment(2, "Петр", "222",
                    90, 40,
                    ElectricityMeterType.SingleTariff,
                    new double[] { 150 })
            };

            var building = new Building("ул. Ленина, 1", apartments);

            int count = building.Count();

            Assert.That(count, Is.EqualTo(2));
        }
    }
}
