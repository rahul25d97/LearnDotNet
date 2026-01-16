// See https://aka.ms/new-console-template for more information

using AsyncPrograming;
using System.Diagnostics;
Console.WriteLine("Async Programing");
Stopwatch stopwatch = Stopwatch.StartNew();
Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Time Started");

AsyncMethods obj =new AsyncMethods(stopwatch);
Task t1 = obj.Task1();
Task t2 = obj.Task2();
Task t3 = obj.Task3();

await Task.WhenAll(t1, t2, t3);
Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : All Task Completed");

Console.WriteLine("----------------------------------");
Console.WriteLine("Sync Programing");
stopwatch = Stopwatch.StartNew();
Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : Time Started");

SyncMehods obj1 = new SyncMehods(stopwatch);
obj1.Task1();
obj1.Task2();
obj1.Task3();

Console.WriteLine(stopwatch.Elapsed.TotalMilliseconds.ToString() + " : All Task Completed");