using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraktion__enkel__variant
{
    public class Dog : Animal //Subklass Dog
    {
       public override void MakeSound() //vi ger dog sin egen version av MakeSound
        {
            Console.WriteLine("Woof!I am the first dog who can speak");
        }
   


    }
    
}
