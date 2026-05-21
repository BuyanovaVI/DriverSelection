using Main;

namespace Tests
{
 
    [TestFixture]
    public class AlgorithmTests
    {
        private List<Driver> _drivers;

        [SetUp]
        public void Setup()
        {
            _drivers = new List<Driver>
        {
            new Driver { Id = 1, X = 0, Y = 0 },
            new Driver { Id = 2, X = 1, Y = 1 },
            new Driver { Id = 3, X = 2, Y = 2 },
            new Driver { Id = 4, X = 3, Y = 3 },
            new Driver { Id = 5, X = 4, Y = 4 },
            new Driver { Id = 6, X = 5, Y = 5 },
            new Driver { Id = 7, X = 9, Y = 9 },
            new Driver { Id = 8, X = 8, Y = 8 },
        };
        }

        [Test]
        public void LinearSearch()
        {
            List<Driver> result = Algorithms.LinearSearch(_drivers, 0, 0);
            Assert.That(result.Count, Is.EqualTo(5));
        }

        [Test]
        public void LinearSearch_ClosestDriver()
        {
            List<Driver> result = Algorithms.LinearSearch(_drivers, 0, 0);
            Assert.That(result[0].Id, Is.EqualTo(1));
        }

        [Test]
        public void LinearSearch_SortedResults()
        {
            List<Driver> result = Algorithms.LinearSearch(_drivers, 0, 0);
            for (int i = 0; i < result.Count - 1; i++)
            {
                double d1 = Algorithms.GetDistance(result[i].X, result[i].Y, 0, 0);
                double d2 = Algorithms.GetDistance(result[i + 1].X, result[i + 1].Y, 0, 0);
                Assert.That(d1, Is.LessThanOrEqualTo(d2));
            }
        }

        [Test]
        public void BubbleSortSearch()
        {
            List<Driver> result = Algorithms.BubbleSortSearch(_drivers, 0, 0);
            Assert.That(result.Count, Is.EqualTo(5));
        }

        [Test]
        public void BubbleSortSearch_ClosestDriver()
        {
            List<Driver> result = Algorithms.BubbleSortSearch(_drivers, 0, 0);
            Assert.That(result[0].Id, Is.EqualTo(1));
        }

        [Test]
        public void BubbleSortSearch_SortedResults()
        {
            List<Driver> result = Algorithms.BubbleSortSearch(_drivers, 0, 0);
            for (int i = 0; i < result.Count - 1; i++)
            {
                double d1 = Algorithms.GetDistance(result[i].X, result[i].Y, 0, 0);
                double d2 = Algorithms.GetDistance(result[i + 1].X, result[i + 1].Y, 0, 0);
                Assert.That(d1, Is.LessThanOrEqualTo(d2));
            }
        }

        [Test]
        public void TopNSearch()
        {
            List<Driver> result = Algorithms.TopNSearch(_drivers, 0, 0);
            Assert.That(result.Count, Is.EqualTo(5));
        }

        [Test]
        public void TopNSearch_ClosestDriver()
        {
            List<Driver> result = Algorithms.TopNSearch(_drivers, 0, 0);
            Assert.That(result[0].Id, Is.EqualTo(1));
        }

        [Test]
        public void TopNSearch_SortedResults()
        {
            List<Driver> result = Algorithms.TopNSearch(_drivers, 0, 0);
            for (int i = 0; i < result.Count - 1; i++)
            {
                double d1 = Algorithms.GetDistance(result[i].X, result[i].Y, 0, 0);
                double d2 = Algorithms.GetDistance(result[i + 1].X, result[i + 1].Y, 0, 0);
                Assert.That(d1, Is.LessThanOrEqualTo(d2));
            }
        }

    }
}