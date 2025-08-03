using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Erwin_Muega_PT1
{
    internal class BankAccount
        // ito ang pantawag kapag ang isang variables na tatawagin sa mismong pag call ng output
    {
        private int bankNumber;
        private string bankHolder;
        private double bankBalance;

        public int BankNumber
        {
            set{
                bankNumber = value;
            }
            get
            {
                return bankNumber;
            }
        }
        public string BankHolder
        {
            set
            {
                bankHolder = value;
            }
            get 
            {
                return bankHolder;
            }
        }
        public double BankBalance
        {
           
            get
            {
                return bankBalance;
            }
        }

        public void Withdraw(double money)
        {
            if (money <= BankBalance)
                //ang loop naman na to ay para sa pag withdraw within ang laman ng balance lilitaw ang else kapag somobra ang withdaw pero kulang ang balance
            {
                bankBalance -= money;
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }
        public void Deposit(double money)
            //ang loop naman dito ay kailanagan ang input ng interget or pera ay always positive
        {
            if (money > 0)
            {
                bankBalance += money;
            }
            else
            {
                Console.WriteLine("Amount to cash in must be positive.");
            }
        }
    }
}
