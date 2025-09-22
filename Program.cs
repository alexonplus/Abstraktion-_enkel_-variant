namespace Abstraktion__enkel__variant
{

    //3. Abstraktion – enkel variant

    //Skapa en abstract basklass Animal med en abstrakt metod MakeSound().
//Skapa två subklasser: Dog och Cat som skriver ut "Woof!" respektive "Meow!".
//I Main, skapa ett Dog- och ett Cat-objekt och anropa MakeSound() för båda.



    internal class Program
    {
        static void Main(string[] args)
        {
            
            Animal dog = new Dog(); // Skapar ett Dog-objekt
            
            Animal cat = new Cat(); // Skapar ett Dog-objekt
            
            // Anropar MakeSound() på båda objekten
            
            dog.MakeSound();
            
            cat.MakeSound();
        }
    }
}
