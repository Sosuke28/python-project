using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise2
{
    internal class Allowance
    {
        private int peraKo;
        private string mikaPera;
        private double patakaKu;

        public int PeraKo
        {
            set
            {
                peraKo = value;
            }
            get
            {
                return peraKo;
            }
        }
        public string MikaPera
        {
            set
            {
                mikaPera = value;
            }
            get
            {
                return mikaPera;
            }

        }
        public double PatakaKu
        {
            get
            {
                return patakaKu;
            }
        }
        public void withdraw(double money)
        {
            if (money <= PatakaKu)
            {
                patakaKu -= money;
            }
            else
            {
                Console.WriteLine("Kulang ang Pera mo");
            }

        }
        public void deposit(double money)
        {
            if (money > 0)
            {
                patakaKu += money;
            }
            else
            {
                Console.WriteLine("kailangan meron papasok");
            }
        }
    }
}
