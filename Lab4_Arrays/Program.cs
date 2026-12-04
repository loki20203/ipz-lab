using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab4_SelfStudy.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab4_Arrays.Run(); Lab4_SelfStudy.Run(); }
        else Lab4_Arrays.Run();
    }
}
