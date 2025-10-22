using ArvOevningTvSpel.Characters;

namespace ArvOevningTvSpel
{
    internal class Battle
    {
        public static bool StartBattle(Hero hero, Enemy enemy)
        {
            bool victory = false;
            Console.WriteLine($"A wild {enemy.Name} appears!");
            Console.WriteLine($"{hero.Name} engages in battle with {enemy.Name}!");
            while (hero.HP > 0 && enemy.HP > 0)
            {
                enemy.TakeDamage(hero.Attack());
                Console.ReadKey();
                if (enemy.HP > 0)
                {
                    Console.WriteLine();
                    hero.TakeDamage(enemy.Attack());
                    Console.ReadKey();
                }
                Console.WriteLine();
            }
            if (hero.HP > 0)
            {
                Utility.PrintColoredMessage($"{hero.Name} has defeated the {enemy.Name}!", ConsoleColor.Green);
                victory = true;
            }
            else
            {
                Utility.PrintColoredMessage($"{hero.Name} has been defeated by the {enemy.Name}...", ConsoleColor.Red);
                victory = false;
            }
            return victory;
        }
    }
}
