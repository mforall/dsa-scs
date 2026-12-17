using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MonteCarloGaltonBoardSimulation
{
    public class ThreadSafeRandom
    {
        private static readonly Random random = new Random();
        private ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();
        public double NextDouble()
        {
            try
            {
                rwLock.EnterWriteLock();
                return random.NextDouble();
            }
            finally
            {
                rwLock.ExitWriteLock();
            }
        }
    }
}
