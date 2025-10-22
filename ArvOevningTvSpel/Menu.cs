using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArvOevningTvSpel
{
    internal class Menu
    {
        public static void ShowMainMenu()
        {
            Console.WriteLine("=== Main Menu ===");
            Console.WriteLine("1. Start New Game");
            Console.WriteLine("2. Exit");
            Console.Write("Select an option: ");
        }

        public static void ShowCharacterSelection()
        {
            Console.WriteLine("=== Character Selection ===");
            Console.WriteLine("1. Knight");
            Console.WriteLine("2. Mage");
            Console.WriteLine("3. Hunter");
            Console.Write("Select your hero: ");
        }
    }
}
