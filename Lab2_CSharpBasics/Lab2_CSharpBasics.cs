using System;
using System.Globalization;
internal static class LabDemo {
 public static void Run() { Show(100,4.5f,"Hero",true,10,4); Show(0,2.5f,"Knight",false,8,3); }
 static void Show(int health,float speed,string playerName,bool isAlive,int a,int b) {
  Console.WriteLine("Player: " + playerName); Console.WriteLine("Health: " + health);
  Console.WriteLine("Speed: " + speed.ToString("0.0",CultureInfo.InvariantCulture));
  Console.WriteLine("Is alive: " + isAlive); Console.WriteLine("Sum: " + (a+b));
  Console.WriteLine("Difference: " + (a-b)); Console.WriteLine("Product: " + (a*b));
  Console.WriteLine("Health > 0: " + (health>0)); Console.WriteLine($"Player {playerName} | HP: {health}");
 }
}
