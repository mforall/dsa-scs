using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteCarloGaltonBoardSimulation
{
    class Program
    {

        internal static ThreadSafeRandom random = new ThreadSafeRandom();

        static void Main(string[] args)
        {
            ISimulator galtonBoardSimulator = new GaltonBoardSimulator();

            var driver = new MonteCarloDriver(galtonBoardSimulator);

            List<int> problemSizes = new List<int>() { 2, 4, 16, 256, 65536, 1048576 };
            int repetitions = 5;

            foreach (int n in problemSizes)
            {
                List<double> results = new List<double>();
                Parallel.For(0, repetitions, (i) =>
                {
                    results.Add(driver.EstimateExpectedValue(n));
                });

                Console.WriteLine($"{n}, {String.Join(", ", results)}");
            }


// Console.WriteLine($"By using {n} simulations, the estimate for the true expected value is {estimatedExpectedValue}");
 
            Console.ReadKey();
        }
    }
}
