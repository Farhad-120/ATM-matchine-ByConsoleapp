using System.Threading.Channels;

namespace ConsoleApp1
{
   class Program
    {
        static void Main(string[] args)
        {
            ATMmachine ATM= new ATMmachine();
            ATM.Start();
        }
    }

    class ATMmachine
    {
       private double balance = 1000.00;

        public void Start()
        {
            Console.WriteLine("==========Welcome==============");
            Console.WriteLine("For chack balance Click 1");
            Console.WriteLine("For Deposite Click 2");
            Console.WriteLine("For Withdraw Click 3");
          
            Console.WriteLine("For Exit click 4");



            Console.WriteLine(" Please Chose your buttom ");

               int button = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n---------------------------");

            switch (button)
            {
                case 1:
                    Console.WriteLine($"Your balance:{balance} Bdt");
                    break;
                case 2:
                    Console.WriteLine("Add your money please");
                    double Depositemoney=Convert.ToDouble(Console.ReadLine());
                    balance += Depositemoney;
                    Console.WriteLine($"SuccessFully {Depositemoney} Deposite");
                    Console.WriteLine("=============================================");
                    Console.WriteLine($"New Blance: {balance} BDT");
                    break;

                case 3:
                    Console.WriteLine("how money you want Withdraw!!");
                    double Withdrawmoney = Convert.ToDouble(Console.ReadLine());
                    if (Withdrawmoney<=balance)
                    {
                        balance-= Withdrawmoney;
                        Console.WriteLine($"Withdra money :{Withdrawmoney} BDT Successfull!!");
                        Console.WriteLine("=============================================");
                        Console.WriteLine($"New balance :{balance} Bdt");
                    }
                    else
                    {
                        Console.WriteLine("==================================");
                        Console.WriteLine("Not enough balance!!");
                    }
                    break;
                    case 4:
                    Console.WriteLine("Thank you! please get out your Master  card!!");
                    break;

                default:

                    Console.WriteLine("You click wrong ! please click 1,2,3,4");
                    break;

            }


        }
      
    
    }



}