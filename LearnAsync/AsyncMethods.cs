using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncPrograming
{
    internal class AsyncMethods
    {
        Stopwatch stopwatch;
        public AsyncMethods(Stopwatch _stopwatch) { 
        stopwatch = _stopwatch;
        }
        internal async Task Task1()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 1 Start");
            await Task.Delay(5000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 1 End");

        }

        internal async Task Task2()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 2 Start");
            await Task.Delay(10000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 2 End");
        }

        internal async Task Task3()
        {
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 3 Start");
            await Task.Delay(5000);
            Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Task 3 End");


        }
    }
}
