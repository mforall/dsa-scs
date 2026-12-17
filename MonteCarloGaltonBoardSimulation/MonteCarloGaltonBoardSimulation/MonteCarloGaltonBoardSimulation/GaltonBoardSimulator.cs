using System;

namespace MonteCarloGaltonBoardSimulation
{
    internal class GaltonBoardSimulator : ISimulator
    {
        int pinLayers = 7;
        double probabilityRight = 0.5;

        public GaltonBoardSimulator(int pinLayers = 7, double probabilityRight = 0.5)
        {
            this.pinLayers = pinLayers;
            this.probabilityRight = probabilityRight;
        }

        // The mean (expected value) is pinLayers * probabilityRight
        public double Simulate()
        {
            int countRight = 0;

            for (int i = 0; i < pinLayers; i++)
            {
                double randomValue = Program.random.NextDouble();
                if (randomValue < probabilityRight)
                {
                    countRight++;
                }
            }

            return countRight;
        }
    }
}