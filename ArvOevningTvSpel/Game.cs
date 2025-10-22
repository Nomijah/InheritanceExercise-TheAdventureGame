using ArvOevningTvSpel.Characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArvOevningTvSpel
{
    internal class Game
    {
        private static int enemyCount = 3;
        public static void Run()
        {
            bool keepPlaying = true;
            while (keepPlaying)
            {
                Console.Clear();
                Menu.ShowMainMenu();
                switch (Utility.GetUserChoice(1, 2))
                {
                    case 1:
                        StartNewGame();
                        keepPlaying = PlayAgain();
                        break;
                    case 2:
                        keepPlaying = false;
                        break;
                }
            }
            Console.WriteLine("Thank you for playing! Goodbye!");
        }

        public static void StartNewGame()
        {
            Menu.ShowCharacterSelection();
            var heroChoice = Utility.GetUserChoice(1, 3);
            var heroName = Utility.GetUserName();
            var hero = Utility.CreateHero(heroChoice, heroName);

            Console.Clear();
            Console.WriteLine("The adventure starts!");
            hero.Introduce();
            Utility.AnyKeyToContinue();
            var adventureSuccessful = EncounterEnemies(hero);

            if (adventureSuccessful)
            {
                Console.WriteLine($"\nCongratulations {hero.Name}! You have defeated all the enemies!");
            }
            else
            {
                Console.WriteLine($"\n{hero.Name} has fallen in battle. Game Over.");
            }
        }

        public static bool PlayAgain()
        {
            Console.Write("Do you want to play again? (y/n): ");
            string input = Console.ReadLine().ToLower();
            return input == "y" || input == "yes";
        }

        public static bool EncounterEnemies(Hero hero)
        {
            for (int i = 1; i <= enemyCount; i++)
            {
                var enemy = Enemy.GetRandomEnemy();
                Console.WriteLine($"\nAn enemy approaches! It's a horrible {enemy.Name}!");
                if (Battle.StartBattle(hero, enemy))
                {
                    HealChance(hero);
                    Utility.AnyKeyToContinue();
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public static void HealChance(Hero hero)
        {
            var rng = new Random();
            int chance = rng.Next(1, 101);
            if (chance <= 30)
            {
                Console.WriteLine($"{hero.Name} finds {Utility.GetRandomFood()} and eats it.");
                int healAmount = rng.Next(2, 9);
                hero.Heal(healAmount);
            }
        }

    }
}
