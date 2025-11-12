using NUnit.Framework;
using алгоритмы;

namespace Algorithms.Tests
{
    [TestFixture]
    public class SearchTests//Проверка
    {
        [SetUp]
        public void Setup()
        {
            Search.n = 10;
            Search.m = 10;
            Search.map = new int[Search.n, Search.m];
            Search.Drivers.Clear();

            
            Search.Drivers[1] = new Search.Driver(1f, 1f, 1, 1);
            Search.Drivers[2] = new Search.Driver(2f, 2f, 2, 2);
            Search.Drivers[3] = new Search.Driver(3f, 3f, 3, 3);
            Search.Drivers[4] = new Search.Driver(4f, 4f, 4, 4);
            Search.Drivers[5] = new Search.Driver(5f, 5f, 5, 5);
        }

        [Test]
        public void AllMethodsReturnSameResult_ForTargetAtCenter()
        {
            float targetX = 5f;
            float targetY = 5f;

            var result1 = Search.Order1(targetX, targetY);
            var result2 = Search.Order2(targetX, targetY);
            var result3 = Search.Order3(targetX, targetY);

            Assert.IsNotNull(result1);
            Assert.IsNotNull(result2);
            Assert.IsNotNull(result3);

            CollectionAssert.AreEquivalent(result1, result2);
            CollectionAssert.AreEquivalent(result1, result3);
            Assert.That(result1.Count, Is.LessThanOrEqualTo(5));
        }

        [Test]
        public void MethodsHandleEmptyDriversList()
        {
            Search.Drivers.Clear();
            var result = Search.Order1(5f, 5f);
            Assert.IsNotNull(result);
            Assert.IsEmpty(result); 
        }

        [Test]
        public void MethodsHandleOutOfBoundsCoordinates()
        {
            var result = Search.Order1(-1f, -1f);
            Assert.IsNotNull(result);
            Assert.IsEmpty(result); 
        }

        [Test]
        public void MethodsReturnCorrectOrderForKnownDistances()
        {
            float targetX = 0f;
            float targetY = 0f;

            var result1 = Search.Order1(targetX, targetY);
            var result2 = Search.Order2(targetX, targetY);
            var result3 = Search.Order3(targetX, targetY);

            Assert.That(result1.Count, Is.GreaterThanOrEqualTo(5)); 
            Assert.That(result1[0], Is.EqualTo(1));
            Assert.That(result1[1], Is.EqualTo(2));
            Assert.That(result1[2], Is.EqualTo(3));
            Assert.That(result1[3], Is.EqualTo(4));
            Assert.That(result1[4], Is.EqualTo(5));
        }
    }
}