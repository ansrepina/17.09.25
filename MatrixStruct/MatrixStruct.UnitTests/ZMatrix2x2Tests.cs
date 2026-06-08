using System;
using NUnit.Framework;
using MatrixStruct;
using System.Numerics;

namespace MatrixStruct.UnitTests

{
    public class ZMatrix2x2Tests

    {
        const double Tol = 1e-13;

        [Test]
        public void Constructor_ValidArray_ElementsSet()
        {
            var arr = new double[,] { { 1.0, 2.0 }, { 3.0, 4.0 } };
            var m = new ZMatrix2x2(arr);
            Assert.That(m.M00, Is.EqualTo(1.0).Within(Tol));
            Assert.That(m.M01, Is.EqualTo(2.0).Within(Tol));
            Assert.That(m.M10, Is.EqualTo(3.0).Within(Tol));
            Assert.That(m.M11, Is.EqualTo(4.0).Within(Tol));
        }

        [Test]
        public void Constructor_Null_ThrowsArgumentNullException()
        {
            Assert.That(() => new ZMatrix2x2(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_WrongSize_ThrowsArgumentException()
        {
            var arr = new double[3, 3];
            Assert.That(() => new ZMatrix2x2(arr), Throws.ArgumentException);
        }

        [Test]
        public void TrackAndDeterminant_CorrectValues()
        {
            var m = new ZMatrix2x2(new double[,] { { 1.5, 2.0 }, { -3.25, 4.125 } });
            double expectedTrack = 1.5 + 4.125;
            double expectedDet = 1.5 * 4.125 - 2.0 * (-3.25);
            Assert.That(m.Track, Is.EqualTo(expectedTrack).Within(Tol));
            Assert.That(m.Determinant, Is.EqualTo(expectedDet).Within(Tol));
        }

        [Test]
        public void ToString_Format_IsTwoLinesWithSpacesAndInvariantCulture()
        {
            var m = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });
            string s = m.ToString();
            Assert.That(s, Is.EqualTo("1 2\n3 4"));

            var m2 = new ZMatrix2x2(new double[,] { { 1.5, -2.25 }, { 3.125, 0 } });
            string s2 = m2.ToString();
            Assert.That(s2, Is.EqualTo("1.5 -2.25\n3.125 0"));
        }

        [Test]
        public void Equals_IdenticalMatrices_ReturnsTrue_And_HashCodesEqual()
        {
            var a = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });
            var b = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a == b, Is.True);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void Equals_AlmostEqualMatrices_ReturnsTrue_And_HashCodesEqual()
        {
            var a = new ZMatrix2x2(new double[,] { { 1.0, 2.0 }, { 3.0, 4.0 } });
            var b = new ZMatrix2x2(new double[,] { { 1.0 + 1e-14, 2.0 - 1e-14 }, { 3.0 + 5e-14, 4.0 - 5e-14 } });
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void Equals_WrongType_ReturnsFalse()
        {
            var a = new ZMatrix2x2(new double[,] { { 0, 0 }, { 0, 0 } });
            object obj = new object();
            Assert.That(a.Equals(obj), Is.False);
        }


        [Test]

        public void Addition_PerElementAddition_Works()
        {

            var a = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });

            var b = new ZMatrix2x2(new double[,] { { 5, 6 }, { 7, 8 } });

            var c = a + b;

            Assert.That(c.M00, Is.EqualTo(6).Within(Tol));

            Assert.That(c.M01, Is.EqualTo(8).Within(Tol));

            Assert.That(c.M10, Is.EqualTo(10).Within(Tol));

            Assert.That(c.M11, Is.EqualTo(12).Within(Tol));

        }

        [Test]
        public void ScalarMultiplication_LeftAndRight_Works()
        {
            var m = new ZMatrix2x2(new double[,] { { 1, -2 }, { 0.5, 4 } });
            var r1 = m * 3;
            var r2 = 3 * m;
            Assert.That(r1.M00, Is.EqualTo(3).Within(Tol));
            Assert.That(r1.M01, Is.EqualTo(-6).Within(Tol));
            Assert.That(r1.M10, Is.EqualTo(1.5).Within(Tol));
            Assert.That(r1.M11, Is.EqualTo(12).Within(Tol));
            Assert.That(r2.M00, Is.EqualTo(r1.M00).Within(Tol));
            Assert.That(r2.M01, Is.EqualTo(r1.M01).Within(Tol));
            Assert.That(r2.M10, Is.EqualTo(r1.M10).Within(Tol));
            Assert.That(r2.M11, Is.EqualTo(r1.M11).Within(Tol));
        }

        [Test]
        public void MatrixMultiplication_CorrectResult()
        {
            var a = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });
            var b = new ZMatrix2x2(new double[,] { { 5, 6 }, { 7, 8 } });
            var c = a * b;
            Assert.That(c.M00, Is.EqualTo(19).Within(Tol));
            Assert.That(c.M01, Is.EqualTo(22).Within(Tol));
            Assert.That(c.M10, Is.EqualTo(43).Within(Tol));
            Assert.That(c.M11, Is.EqualTo(50).Within(Tol));
        }

        [Test]
        public void Inequality_DifferentMatrices_ReturnsTrue()
        {
            var a = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4 } });
            var b = new ZMatrix2x2(new double[,] { { 1, 2 }, { 3, 4.1 } });
            Assert.That(a == b, Is.False);
            Assert.That(a != b, Is.True);
        }
    }

}