int smallCost =25;
int largeCost = 35;
double taxRate = 0.06;
Console.WriteLine("Enter the small number :");
int smalCost = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter the large number : ");
int largCost = Convert.ToInt32(Console.ReadLine());
double costBefore = (smalCost*smallCost) + (largCost * largeCost);
double Tax = costBefore * taxRate;
double costAfter = costBefore + Tax;
Console.WriteLine($"The number of small carpets = {smalCost}");
Console.WriteLine($"The number of large carpets = {largCost}");
Console.WriteLine($"The price of the small carpets = {smallCost}");
Console.WriteLine($"The price of the large carpets = {largeCost}");
Console.WriteLine($"cost = {costBefore}");
Console.WriteLine($"Tax = {Tax}");
Console.WriteLine($"Total cost = {costAfter}");
Console.WriteLine("This estimate is valid for 30 days");

