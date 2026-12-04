using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab7_SelfStudy.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab7_Inheritance.Run(); Lab7_SelfStudy.Run(); }
        else Lab7_Inheritance.Run();
    }
}
