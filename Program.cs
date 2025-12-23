Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Введіть висоту ялинки");
int height = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < height; i++)
{
    for (int j = 0; j < height - i - 1; j++)
    {
        Console.Write(" ");
    }
    for (int k = 0; k < 2 * i + 1; k++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}