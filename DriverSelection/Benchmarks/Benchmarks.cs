using BenchmarkDotNet.Attributes;
using Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Benchmarks
{
    [MemoryDiagnoser]
    public class Benchmark
    {
        private List<Driver> _drivers;

        [Params(100, 1000, 10000)]
        public int DriverCount;

        [GlobalSetup]
        public void Setup()
        {
            Random rnd = new Random(42);
            _drivers = new List<Driver>();

            for (int i = 0; i < DriverCount; i++)
            {
                _drivers.Add(new Driver
                {
                    Id = i,
                    X = rnd.Next(0, 1000),
                    Y = rnd.Next(0, 1000)
                });
            }
        }

        [Benchmark]
        public List<Driver> LinearSearch()
            => Algorithms.LinearSearch(_drivers, 500, 500);

        [Benchmark]
        public List<Driver> BubbleSortSearch()
            => Algorithms.BubbleSortSearch(_drivers, 500, 500);

        [Benchmark]
        public List<Driver> TopNSearch()
            => Algorithms.TopNSearch(_drivers, 500, 500);
    }
}
