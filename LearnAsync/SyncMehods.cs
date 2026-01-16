using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncPrograming
{
    internal class SyncMehods
    {
        Stopwatch stopwatch;
        public SyncMehods(Stopwatch _stopwatch)
        {
            stopwatch = _stopwatch;
        }
        internal void Task1()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 1 Start");
            Thread.Sleep(5000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 1 End");

        }

        internal void Task2()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 2 Start");
            Thread.Sleep(10000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 2 End");
        }

        internal void Task3()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 3 Start");
            Thread.Sleep(5000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 3 End");
        }
    }

}
