using System.Numerics;

namespace FaktoreringTeknologi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program p = new Program();
            Console.WriteLine("Indtast dit tal");
            ulong.TryParse(Console.ReadLine(), out ulong inputNumber);



            Task.Run(() => p.GetFactors(inputNumber))
                .ContinueWith(task =>
                {
                    foreach (ulong factor in task.Result)
                    {
                        Console.WriteLine(factor);
                    }
                });
            Console.ReadKey();
        }
          

        public async Task <List<ulong>> GetFactors(ulong number)
        {
            List<ulong> factors = new List<ulong>();
            for (ulong i = 1; i  <= number; i++)
            {
                if(number % i == 0)
                {
                    factors.Add(i);
                }
            }
            return factors;

        }


    }
}
