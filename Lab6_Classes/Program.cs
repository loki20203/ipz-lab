using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab6_SelfStudy.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab6_Classes.Run(); Lab6_SelfStudy.Run(); }
        else Lab6_Classes.Run();
    }
}
