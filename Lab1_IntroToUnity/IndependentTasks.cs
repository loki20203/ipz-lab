using System;
internal static class IndependentTasks {
 public static void Run() { Console.WriteLine("MyFirstScene: rotation started!"); foreach (var t in new[] {0,1,2,3}) Console.WriteLine($"Cube rotation after {t}s: {20*t} degrees"); Console.WriteLine("Sphere and Plane remain stationary."); }
}
