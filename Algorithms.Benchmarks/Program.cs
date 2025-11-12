using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using алгоритмы;
namespace Algorithms.Benchmarks
{
    [MemoryDiagnoser]
    public class SearchBenchmarks
    {
        private const int N = 100;
        private const int M = 100;
        private const int DriverCount = 1000;
        private float _targetX;
        private float _targetY;

        [GlobalSetup]
        public void Setup()
        {
            Search.n = N;
            Search.m = M;
            Search.map = new int[N, M];
            Search.Drivers.Clear();

            Random rand = new Random(42);

            for (int id = 1; id <= DriverCount; id++)
            {
                float x = (float)(rand.NextDouble() * N);
                float y = (float)(rand.NextDouble() * M);
                int cellX = (int)Math.Floor(x);
                int cellY = (int)Math.Floor(y);

                if (cellX >= N || cellY >= M) continue;
                if (Search.map[cellX, cellY] != 0) continue;

                Search.Drivers[id] = new Search.Driver(x, y, cellX, cellY);
                Search.map[cellX, cellY] = id;
            }

            _targetX = N / 2f;
            _targetY = M / 2f;
        }

        [Benchmark]
        public List<int> Order1() => Search.Order1(_targetX, _targetY);

        [Benchmark]
        public List<int> Order2() => Search.Order2(_targetX, _targetY);

        [Benchmark]
        public List<int> Order3() => Search.Order3(_targetX, _targetY);
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //Search.Full();
                var summary = BenchmarkRunner.Run<SearchBenchmarks>();
                Console.WriteLine("Бенчмарк завершён!");
                Console.WriteLine("Бенчмарк завершён.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex);
                Console.ReadKey();
            }
        }
    }
}
