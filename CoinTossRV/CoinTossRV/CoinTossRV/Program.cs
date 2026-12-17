using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinTossRV
{
    class Program
    {
        static void Main(string[] args)
        {
            Random r = new Random();

            int n = 10000;

            double result = 0;

            for (int i = 0; i < n; i++)
            {
                double x = r.NextDouble();

                if (x < 0.25) // 0.25 probability
                {
                    // HH
                    result += 3.5;
                }
                // if (x >= 0.25 && x < 0.75) equivalent
                else if (x < 0.75) // x is between 0.25 and 0.75... 0.5 probability
                {
                    result += -1;
                }
                else // x is between 0.75 and 1.0.. 0.25 probability
                {
                    result += -2;
                }
            }

            double expectancy = result / n;

            Console.WriteLine(expectancy);
            Console.ReadKey();
        }
    }
}
