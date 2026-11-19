using System.Security.Cryptography;

namespace SocketProgramingOpg3
{
    internal class Program
    {
        static void Main(string[] args)
        {

          Globals GlobalSums = new Globals();
           GlobalSums.t1.Start();
            GlobalSums.t2.Start();
            GlobalSums.t3.Start();

           

            GlobalSums.t1.Join();
            GlobalSums.t2.Join();
            GlobalSums.t3.Join();
            Console.WriteLine(GlobalSums.mySum1);
            Console.WriteLine(GlobalSums.mySum2);
            Console.WriteLine(GlobalSums.mySum3);
            //GlobalSums.mainSum = GlobalSums.mySum1 + GlobalSums.mySum2 + GlobalSums.mySum3;
            Console.Write($"sum of all numbers: {GlobalSums.mainSum}");
        }
        public class Globals
        {
            public int mainSum;

            public int mySum1 = 0;
            public int mySum2 = 0;
            public int mySum3 = 0;
            public Thread t1;
            public Thread t2;
            public Thread t3;

            public Globals()
            {
                 t1 = new Thread(delegate ()
                {

                    for (int i = 0; i < 10000; i++)
                    {
                        int randomNumber = Random.Shared.Next(1, 10);
                        mySum1 += randomNumber;
                        mainSum += randomNumber;
                    }
                    

                });

                 t2 = new Thread(delegate ()
                {
                   // Thread.Sleep(2000);
                    for (int i = 0; i < 10000; i++)
                    {
                        int randomNumber = Random.Shared.Next(1, 10);
                        mySum2 += randomNumber;
                        mainSum += randomNumber;
                    }
               
                });
                 t3 = new Thread(delegate ()
                {
                    
                    for (int i = 0; i < 10000; i++)
                    {
                        int randomNumber = Random.Shared.Next(1, 10);
                        mySum3 += randomNumber;
                        mainSum += randomNumber;
                    }
                
                });
                
                



            }
        }
          


    }
}
