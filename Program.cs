using System;

int targetnumber = Random.Shared.Next(1, 101);
int guess = 0;

Console.WriteLine("Guess the number!");

while (guess != targetnumber)
{
    Console.Write("Enter your guess number: ");

    string? input = Console.ReadLine();

    if (!int.TryParse(input, out guess))
    {
        Console.WriteLine("Please enter a valid number!");

        continue;
    }

    if (guess < targetnumber)
    {
        Console.WriteLine("Low....");
    }
    else if (guess > targetnumber)
    {
        Console.WriteLine("High...");
    }
    else
    {
        Console.WriteLine($"You guessed the correct number: {targetnumber}");
    }
}