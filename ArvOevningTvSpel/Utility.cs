using ArvOevningTvSpel.Characters;
using ArvOevningTvSpel.Characters.Heroes;

namespace ArvOevningTvSpel
{
    internal class Utility
    {
        public static int GetUserChoice(int min, int max)
        {
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < min || choice > max)
            {
                Console.Write($"Invalid choice. Please select a valid option ({min}-{max}): ");
            }
            return choice;
        }

        public static Hero CreateHero(int choice, string name)
        {
            switch (choice)
            {
                case 1:
                    return new Knight(name);
                case 2:
                    return new Mage(name);
                case 3:
                    return new Hunter(name);
                default:
                    throw new ArgumentException("Invalid hero choice");
            }
        }
        public static string GetUserName()
        {
            Console.Write("Enter the name of your hero: ");
            return Console.ReadLine();
        }

        public static string GetRandomFood()
        {
            var foods = new List<string> { "an apple", "a loaf of bread", "a Happy Meal", "some catnip", "a grilled cheese sandwich" };
            var rng = new Random();
            int index = rng.Next(foods.Count);
            return foods[index];
        }

        public static void AnyKeyToContinue()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public static void PrintColoredMessage(string message, ConsoleColor color)
        {
            var previousColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = previousColor;
        }
    }
}
