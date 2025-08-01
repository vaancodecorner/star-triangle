int rows = 0;
Console.WriteLine("Enter a number:");
rows = int.Parse(Console.ReadLine());

for (int i = 1; i <= rows; i++)
{
    for (int j = 1; j <= rows-i; j++)
    {
        Console.Write(" ");
    }
    for (int k = 1; k <=i; k++)
    {
        Console.Write(" *");
    }
    Console.WriteLine();
}

