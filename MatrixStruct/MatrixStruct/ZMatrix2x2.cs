using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatrixStruct
{
    public struct ZMatrix2x2 : IEquatable<ZMatrix2x2>
    {
        private double[,] matrix;
        private const double Tolerance = 1e-13;

        public ZMatrix2x2(double[,] values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            if (values.GetLength(0) != 2 || values.GetLength(1) != 2)
                throw new ArgumentException("Массив должен быть размером 2x2", nameof(values));
            matrix = new double[2, 2];
            matrix[0, 0] = values[0, 0];
            matrix[0, 1] = values[0, 1];
            matrix[1, 0] = values[1, 0];
            matrix[1, 1] = values[1, 1];
        }

        public double M00 => GetElement(0, 0);
        public double M01 => GetElement(0, 1);
        public double M10 => GetElement(1, 0);
        public double M11 => GetElement(1, 1);

        private double GetElement(int i, int j)
        {
            return matrix == null ? 0.0 : matrix[i, j];
        }

        public double Track => M00 + M11;
        public double Determinant => M00 * M11 - M01 * M10;

        public override string ToString()
        {
            string f00 = M00.ToString("G", CultureInfo.InvariantCulture);
            string f01 = M01.ToString("G", CultureInfo.InvariantCulture);
            string f10 = M10.ToString("G", CultureInfo.InvariantCulture);
            string f11 = M11.ToString("G", CultureInfo.InvariantCulture);
            return $"{f00} {f01}\n{f10} {f11}";
        }

        public bool Equals(ZMatrix2x2 other)
        {
            return AlmostEqual(M00, other.M00)
                && AlmostEqual(M01, other.M01)
                && AlmostEqual(M10, other.M10)
                && AlmostEqual(M11, other.M11);
        }

        public override bool Equals(object obj)
        {
            if (obj is ZMatrix2x2 z) return Equals(z);
            return false; 
        }

        public override int GetHashCode()
        {
            unchecked
            {
                const int seed = 17;
                const int mult = 23;
                long q0 = (long)Math.Round(M00 / Tolerance);
                long q1 = (long)Math.Round(M01 / Tolerance);
                long q2 = (long)Math.Round(M10 / Tolerance);
                long q3 = (long)Math.Round(M11 / Tolerance);

                int hash = seed;
                hash = hash * mult + (int)(q0 ^ (q0 >> 32));
                hash = hash * mult + (int)(q1 ^ (q1 >> 32));
                hash = hash * mult + (int)(q2 ^ (q2 >> 32));
                hash = hash * mult + (int)(q3 ^ (q3 >> 32));
                return hash;          
            }
        }

        private static bool AlmostEqual(double x, double y)
        {
            return Math.Abs(x - y) <= Tolerance;
        }

        public static bool operator ==(ZMatrix2x2 a, ZMatrix2x2 b) => a.Equals(b);
        public static bool operator !=(ZMatrix2x2 a, ZMatrix2x2 b) => !a.Equals(b);

        public static ZMatrix2x2 operator +(ZMatrix2x2 a, ZMatrix2x2 b)
        {
            return new ZMatrix2x2(new double[,]
            {
                { a.M00 + b.M00, a.M01 + b.M01 },
                { a.M10 + b.M10, a.M11 + b.M11 }
            });
        }

        public static ZMatrix2x2 operator *(ZMatrix2x2 m, int k)
        {
            return new ZMatrix2x2(new double[,]
            {
                { m.M00 * k, m.M01 * k },
                { m.M10 * k, m.M11 * k }
            });
        }
        public static ZMatrix2x2 operator *(int k, ZMatrix2x2 m) => m * k;

        public static ZMatrix2x2 operator *(ZMatrix2x2 a, ZMatrix2x2 b)
        {
            double a00 = a.M00, a01 = a.M01, a10 = a.M10, a11 = a.M11;
            double b00 = b.M00, b01 = b.M01, b10 = b.M10, b11 = b.M11;
            double c00 = a00 * b00 + a01 * b10;
            double c01 = a00 * b01 + a01 * b11;
            double c10 = a10 * b00 + a11 * b10;
            double c11 = a10 * b01 + a11 * b11;
            return new ZMatrix2x2(new double[,]
            {
                { c00, c01 },
                { c10, c11 }
            });
        }
    }
}
