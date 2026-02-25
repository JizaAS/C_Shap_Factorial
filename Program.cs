// Let's get back to it Mr Jiza

int x; // For now this is hard coded
int a = 1;
int factor = 1;

Console.Write("Enter X factorial number::  ");
x = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= x; i++)
{
    if (i == 0)
        factor = 1;
    else
        factor = factor * i;
}

Console.WriteLine(factor);
