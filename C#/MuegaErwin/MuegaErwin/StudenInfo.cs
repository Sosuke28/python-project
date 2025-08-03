using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace MuegaErwin
{
    class StudenInfo
    {
        private int studentId;
        private string studentName;
        private double studentMoney;

        public int StudentId
        {
            set
            {
                studentId = value;
            }
            get
            {
                return studentId;
            }
        }
        public string StudentName
        {
            set
            {
                studentName = value;
            }
            get 
            {
                return studentName;
            }
        }
        public double StudentMoney
        {
            get
            {
                return studentMoney;
            }
        }

        public void Cashout(double money)
        {
            if (money <= studentMoney)
            {
                studentMoney -= money;
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }

        public void Cashin(double money)
        {
            if (money > 0)
            {
                studentMoney += money;
            }
            else
            {
                Console.WriteLine("Amount to cash in must be positive.");
            }
        }
    }  
}
