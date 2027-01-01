using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int secret = random.Next(1, 11);
        int guess = 0;

        while (guess != secret)
        {
            Console.Write("Guess a number from 1 to 10: ");
            guess = int.Parse(Console.ReadLine());

            if (guess < secret)
                Console.WriteLine("Too low!");
            else if (guess > secret)
                Console.WriteLine("Too high!");
        }

        Console.WriteLine("Correct! You guessed it.");
    }
}
