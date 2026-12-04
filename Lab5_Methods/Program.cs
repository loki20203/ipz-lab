using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab5_SelfStudy.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab5_Methods.Run(); Lab5_SelfStudy.Run(); }
        else Lab5_Methods.Run();
    }
}
