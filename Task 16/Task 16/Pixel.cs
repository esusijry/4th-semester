using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PixelStruct
{
    public struct Pixel
    {
        const int minValue = 0;
        const int maxValue = 255;

        int r;
        public int R
        {
            get => r;
            set
            {
                if (value < minValue || value > maxValue)
                    throw new ArgumentException("Значение должно быть в диапазоне от 0 до 255");
                r = value;
            }
        }

        int g;
        public int G
        {
            get => g;
            set
            {
                if (value < minValue || value > maxValue)
                    throw new ArgumentException("Значение должно быть в диапазоне от 0 до 255");
                g = value;
            }
        }

        int b;
        public int B
        {
            get => b;
            set
            {
                if (value < minValue || value > maxValue)
                    throw new ArgumentException("Значение должно быть в диапазоне от 0 до 255");
                b = value;
            }
        }

        public int L
        {
            get => (int)Math.Round(0.3 * R + 0.6 * G + 0.1 * B);
        }

        public Pixel(int r, int g, int b) : this()
        {
            R = r;
            G = g;
            B = b;
        }

        public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";

        public override bool Equals(object obj)
        {
            if (obj is Pixel)
            {
                Pixel pixel = (Pixel)obj;

                return R == pixel.R
                    && G == pixel.G
                    && B == pixel.B;
            }

            throw new ArgumentException("Объект для сравнения не является пикселем");
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                const int p = 23;

                hash = hash * p + R.GetHashCode();
                hash = hash * p + G.GetHashCode();
                hash = hash * p + B.GetHashCode();

                return hash;
            }
        }

        public static bool operator ==(Pixel x, Pixel y) =>
            x.Equals(y);

        public static bool operator !=(Pixel x, Pixel y) =>
            !x.Equals(y);

        public static Pixel operator *(double k, Pixel pixel)
        {
            if (k <= 0)
                throw new ArgumentException("Коэффициент должен быть положительным");

            int r = Clamp((int)Math.Round(k * pixel.R));
            int g = Clamp((int)Math.Round(k * pixel.G));
            int b = Clamp((int)Math.Round(k * pixel.B));

            return new Pixel(r, g, b);
        }

        public static Pixel operator *(Pixel pixel, double k) =>
            k * pixel;

        private static int Clamp(int value)
        {
            return value > maxValue ? maxValue : value;
        }
    }
}
