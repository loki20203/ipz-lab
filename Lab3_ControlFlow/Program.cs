using System;
internal static class Program
{
    static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "self")) Lab3_Independent.Run();
        else if (Array.Exists(args, a => a == "all")) { Lab3_ControlFlow.Run(); Lab3_Independent.Run(); }
        else Lab3_ControlFlow.Run();
    }
}
