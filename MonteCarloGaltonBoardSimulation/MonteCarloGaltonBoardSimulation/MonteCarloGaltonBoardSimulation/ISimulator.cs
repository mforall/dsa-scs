namespace MonteCarloGaltonBoardSimulation
{
    public interface ISimulator
    {
        /// <summary>
        /// Perform a simulation and return a "real-value"/double
        /// </summary>
        /// <returns>The result of the simulation (y_i)</returns>
        double Simulate();
    }
}