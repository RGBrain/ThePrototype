
Console.WriteLine("The Prototype");

int number = 0;

do
{
    Console.WriteLine("User 1, enter a number between 1-100");
    number = Convert.ToInt32(Console.ReadLine());

} while (number < 1 || number > 100);

Console.Clear();

int guess = 0;
int noOfGuesses = 0;

do
{
    Console.WriteLine("User 2, guess a number between 1-100");
    guess = Convert.ToInt32(Console.ReadLine());
    noOfGuesses++;
    if (guess < 1 || guess > 100)
    {
        Console.WriteLine("Read that again but more slowly.");
    }
    else if (guess < number)
    {
        Console.WriteLine("Too low, try again.");
    }
    else if (guess > number)
    {
        Console.WriteLine("Too high, try again.");
    }
    else
    {
        Console.WriteLine("Congratulations! You guessed the number!");
    }
    
} while (guess != number);



Console.WriteLine($"You successfully guessed the number {guess} in {noOfGuesses} guesses.");

if (noOfGuesses <= 5)
{
    Console.WriteLine("Fantastic!");
}
else if (noOfGuesses <= 10)
{
    Console.WriteLine("Good job!");
}
else
{
    Console.WriteLine("That was dog shit!");
}
Console.WriteLine();


