using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraktion__enkel__variant
{


     //Skapa en abstract basklass Animal med en abstrakt metod MakeSound().
     //Skapa två subklasser: Dog och Cat som skriver ut "Woof!" respektive "Meow!".
     //I Main, skapa ett Dog- och ett Cat-objekt och anropa MakeSound() för båda.
     // 🔧 Debugg-uppgift: Sätt en brytpunkt i MakeSound() och se hur programmet väljer vilken version (Dog/Cat) som körs.
    
    public class Cat:Animal
    {
        public override void MakeSound() // sama sak som dog men for cat (vi ger dog sin egen version av MakeSound)
        {
            Console.WriteLine("Meow!My name is Schrödinger");
        }
    }
}
