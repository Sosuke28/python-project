namespace Erwin_Muega_PT1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount myaAccount = new BankAccount();
            //declare muna ng bagong varialbes para ma call sa kabilang class at sino ang kukunin at re return
            myaAccount.BankNumber = 12345;
            Console.WriteLine("Your bank number is: " + myaAccount.BankNumber);
            myaAccount.BankHolder = "Taichou";
            Console.WriteLine("Bank Owner: " + myaAccount.BankHolder);
            myaAccount.Deposit(200);
            myaAccount.Withdraw(300);
            Console.WriteLine("Balance: " + myaAccount.BankBalance);
        }
    }
}
