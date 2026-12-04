using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) IndependentTasks.Run();
        else if (Array.Exists(args, a => a == "all")) { LabDemo.Run(); IndependentTasks.Run(); }
        else LabDemo.Run();
    }
}
