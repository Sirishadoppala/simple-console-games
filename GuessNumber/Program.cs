namespace GuessNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number=System.Random.Shared.Next(1, 101);
            while(true)
            {
                Console.WriteLine("Guess the number from 1-100...Enter without any spaces");
                int guess=Convert.ToInt32(Console.ReadLine());
                if (guess==number)
                {
                    break;
                }
                else Console.WriteLine($" Incorrect, the values is {(guess>number ? "too high" : "too low")}");
            }
            Console.WriteLine($"Congratulations! You guessed the number {number} correctly.");
            Console.WriteLine("Press any key to exit");
            Console.ReadKey(true);
        }
    }
}
