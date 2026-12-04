using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab8_SelfStudy.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab8_Interfaces.Run(); Lab8_SelfStudy.Run(); }
        else Lab8_Interfaces.Run();
    }
}
