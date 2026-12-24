using ConsoleApp1.Models;

Console.WriteLine("Hello, World!");




String input = Console.ReadLine();
String[] arr = input.Split(" ");

double lari = 0, dollari = 0, euro1 = 0;


bool isValid =
    double.TryParse(arr[0], out  lari) &&
    double.TryParse(arr[1], out  dollari) &&
    double.TryParse(arr[2], out  euro1);


if (isValid)
{
    Console.WriteLine($"Lari: {lari}, Dollar: {dollari}, Euro: {euro1}");
}
else
{
    Console.WriteLine("jimaa");
}


Console.WriteLine("write array size");
int size = Convert.ToInt32(Console.ReadLine());

for(int i = 0; i < size; i++)
{
    Console.WriteLine($"write {i + 1} element");
    int element = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"element {i + 1} is {element}");
}

Console.WriteLine();
foreach (var item in arr)
{
    Console.WriteLine(item);
}

var player1 = new PlayerModel();
var player2 = new PlayerModel();

player1.Name = "Player 1";
player1.Health = 100;
player1.Weapon = new WeaponModel("AK-47", 10, 30);

player2.Name = "Player 2";
player2.Health = 100;
player2.Weapon = new WeaponModel("M4A1", 8, 25);






