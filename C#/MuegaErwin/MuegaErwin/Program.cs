namespace MuegaErwin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudenInfo myStudent = new StudenInfo();
            myStudent.StudentId = 0528;
            Console.WriteLine("Your student nmber is:" + myStudent.StudentId);
            myStudent.StudentName = "Erwin Muega";
            Console.WriteLine("Student Name: "+ myStudent.StudentName);
            myStudent.Cashin(200);
            myStudent.Cashout(500);
            Console.WriteLine("your money is: " + myStudent.StudentMoney);
        }
    }
}
