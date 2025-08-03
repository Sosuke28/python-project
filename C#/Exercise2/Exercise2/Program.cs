using Microsoft.VisualBasic;

namespace Exercise2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Allowance myPera = new Allowance();
            myPera.PeraKo = 3000;
            Console.WriteLine("ang pera ko ay: " +myPera.PeraKo);
            myPera.MikaPera = "Erwin";
            Console.WriteLine("Ang may pera ay si: " + myPera.MikaPera);
            myPera.deposit(200);
            myPera.withdraw(300);
            Console.WriteLine("pera mo ay: " +  myPera.PatakaKu);
        }
    }
}
