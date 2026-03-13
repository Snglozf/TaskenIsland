using System;
using System.Threading.Tasks;

namespace TaskenIsland
{
    class Program
    {
        
        private static Random _random = new Random();

        static async Task Main(string[] args)
        {
            Console.WriteLine("--- The Asynchronous Medallion ---");
            Console.WriteLine("Type a word to start guessing. Type 'exit' to stop.");

            while (true)
            {
                Console.Write("\nEnter a word: ");
                string input = Console.ReadLine()?.ToLower();

                if (input == "exit") break;
                if (string.IsNullOrWhiteSpace(input)) continue;

                
                _ = RunAndMeasureRecoveryAsync(input);
            }
        }

        
        static async Task RunAndMeasureRecoveryAsync(string word)
        {
            DateTime startTime = DateTime.Now;

            
            int attempts = await RandomlyRecreateAsync(word);

            DateTime endTime = DateTime.Now;
            TimeSpan duration = endTime - startTime;

            
            Console.WriteLine($"\n>> Result for '{word}':");
            Console.WriteLine($"   Attempts: {attempts:N0}");
            Console.WriteLine($"   Time Elapsed: {duration.TotalSeconds:F2} seconds");
        }

        
        static int RandomlyRecreate(string word)
        {
            int attempts = 0;
            string currentGuess = "";

            while (currentGuess != word)
            {
                attempts++;
                char[] guessArray = new char[word.Length];
                
                for (int i = 0; i < word.Length; i++)
                {
                    guessArray[i] = (char)('a' + _random.Next(26));
                }

                currentGuess = new string(guessArray);
            }

            return attempts;
        }
        static Task<int> RandomlyRecreateAsync(string word)
        {
            return Task.Run(() => RandomlyRecreate(word));
        }
    }
}
