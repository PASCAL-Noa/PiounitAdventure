using PiounitAdventure;

namespace TestUnit
{
    public class Tests
    {

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [Test]
        [TestCase(12, 12, 12)]
        [TestCase(24, 12, 45)]
        [TestCase(63.54f, 12, 82)]
        [TestCase(12, 1560000000, 93.504554f)]
        public void VectorCreation(float a, float b, float c)
        {
            Vector3 result = new Vector3(a, b, c);
            Assert.That(result.X, Is.EqualTo(a).Within(0.0001f));
            Assert.That(result.Y, Is.EqualTo(b).Within(0.0001f));
            Assert.That(result.Z, Is.EqualTo(c).Within(0.0001f));
        }

        [Test]
        [TestCase(12, 12, 12, 20.78460969082652752232935609807f)]
        [TestCase(24, 12, 45, 52.392747589718941938963130892811f)]
        [TestCase(63.54f, 12, 82, 104.42859570060300298570248985642f)]
        public void VectorMagnitude(float a, float b, float c, float excepted)
        {
            float magn = new Vector3(a, b, c).Magnitude;
            Assert.That(magn, Is.EqualTo(excepted).Within(0.0001f));
        }

        [Test]
        [TestCase(12, 12, 12, 432)]
        [TestCase(24, 12, 45, 2745)]
        [TestCase(63.54f, 12, 82, 10905.3316f)]
        public void VectorSqrtMagnitude(float a, float b, float c, float excepted)
        {
            float magn = new Vector3(a, b, c).SqrtMagnitude;
            Assert.That(magn, Is.EqualTo(excepted).Within(0.1f));
        }

        [Test]
        [TestCase(3, 4, 5, 0.424264073f, 0.565685451f, 0.707106769f)]
        public void VectorNormalize(float a, float b, float c, float d, float e, float f)
        {
            Vector3 norm = new Vector3(a, b, c);
            norm.Normalize();
            Assert.That(norm.X, Is.EqualTo(d).Within(0.0001f));
            Assert.That(norm.Y, Is.EqualTo(e).Within(0.0001f));
            Assert.That(norm.Z, Is.EqualTo(f).Within(0.0001f));
        }

        [Test]
        [TestCase(3, 4, 5, 1, 2, 3, 4, 6, 8)]
        public void Vector3Addition(float a, float b, float c, float d, float e, float f, float g, float h, float i)
        {
            var vec1 = new Vector3(a, b, c);
            var vec2 = new Vector3(d, e, f);
            var result = vec1 + vec2;
            Assert.That(result.X, Is.EqualTo(g).Within(0.001f));
            Assert.That(result.Y, Is.EqualTo(h).Within(0.001f));
            Assert.That(result.Z, Is.EqualTo(i).Within(0.001f));
        }
    }
}