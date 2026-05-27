namespace PixelStruct.UnitTests
{
    [TestFixture]
    public class PixelTests
    {
        [Test]
        public void ConstructorTest()
        {
            var pixel = new Pixel(120, 45, 200);

            Assert.That(pixel.R, Is.EqualTo(120));
            Assert.That(pixel.G, Is.EqualTo(45));
            Assert.That(pixel.B, Is.EqualTo(200));
        }

        [TestCase(-10)]
        [TestCase(300)]
        public void RSet_WrongValue_ArgumentException(int val)
        {
            var pixel = new Pixel();

            Assert.That(() => pixel.R = val,
                Throws.ArgumentException);
        }

        [TestCase(-10)]
        [TestCase(300)]
        public void GSet_WrongValue_ArgumentException(int val)
        {
            var pixel = new Pixel();

            Assert.That(() => pixel.G = val,
                Throws.ArgumentException);
        }

        [TestCase(-10)]
        [TestCase(300)]
        public void BSet_WrongValue_ArgumentException(int val)
        {
            var pixel = new Pixel();

            Assert.That(() => pixel.B = val,
                Throws.ArgumentException);
        }

        [TestCase(100, 150, 200, 140)]
        [TestCase(0, 0, 0, 0)]
        [TestCase(255, 255, 255, 255)]
        public void BrightnessTest(
            int r,
            int g,
            int b,
            int result)
        {
            var pixel = new Pixel(r, g, b);

            Assert.That(pixel.L, Is.EqualTo(result));
        }

        [TestCase(223, 8, 155, "#DF089B")]
        [TestCase(0, 0, 0, "#000000")]
        [TestCase(255, 255, 255, "#FFFFFF")]
        public void ToStringTest(
            int r,
            int g,
            int b,
            string result)
        {
            var pixel = new Pixel(r, g, b);

            Assert.That(pixel.ToString(),
                Is.EqualTo(result));
        }

        [TestCase(10, 20, 30, 10, 20, 30, true)]
        [TestCase(10, 20, 30, 1, 2, 3, false)]
        public void Equals_TwoPixels_ExpectedResult(
            int r1,
            int g1,
            int b1,
            int r2,
            int g2,
            int b2,
            bool result)
        {
            var pixel1 = new Pixel(r1, g1, b1);
            var pixel2 = new Pixel(r2, g2, b2);

            Assert.That(pixel1.Equals(pixel2),
                Is.EqualTo(result));
        }

        [Test]
        public void Equals_WrongArgument_ArgumentException()
        {
            var pixel = new Pixel();
            var smth = new object();

            Assert.That(() => pixel.Equals(smth),
                Throws.ArgumentException);
        }

        [Test]
        public static void GetHashCodeTest()
        {
            var x = new Pixel(10, 20, 30);
            var y = new Pixel(10, 20, 30);
            var z = new Pixel(1, 2, 3);

            Assert.That(x.Equals(y), Is.True);
            Assert.That(x.Equals(z), Is.False);

            Assert.That(
                x.GetHashCode(),
                Is.EqualTo(y.GetHashCode()));
        }

        [Test]
        public static void ComparisonTest()
        {
            var x = new Pixel(10, 20, 30);
            var y = new Pixel(10, 20, 30);
            var z = new Pixel(1, 2, 3);

            Assert.That(x == y, Is.True);
            Assert.That(x != y, Is.False);

            Assert.That(x == z, Is.False);
            Assert.That(x != z, Is.True);
        }

        [TestCase(1.5, 100, 100, 100, 150, 150, 150)]
        [TestCase(0.5, 100, 100, 100, 50, 50, 50)]
        [TestCase(2.0, 200, 220, 250, 255, 255, 255)]
        public void MultiplicationTest(
            double k,
            int r,
            int g,
            int b,
            int resultR,
            int resultG,
            int resultB)
        {
            var pixel = new Pixel(r, g, b);

            var result =
                new Pixel(resultR, resultG, resultB);

            Assert.That(k * pixel,
                Is.EqualTo(result));
        }

        [Test]
        public void Multiplication_WrongCoefficient_ArgumentException()
        {
            var pixel = new Pixel(10, 20, 30);

            Assert.That(() => 0 * pixel,
                Throws.ArgumentException);
        }
    }
}