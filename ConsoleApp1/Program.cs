Console.WriteLine("please how many small capet");
int small = Convert.ToInt32(System.Console.ReadLine());
Console.WriteLine("Number of large");
int large = Convert.ToInt32(System.Console.ReadLine());

Console.WriteLine($"the price of small one is {small*=25}");
Console.WriteLine($"the price of small one is {large*=35}");

Console.WriteLine($"total price after tax {large+small+6.6}$");