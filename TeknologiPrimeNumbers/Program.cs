using System.ComponentModel;

namespace TeknologiPrimeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Indtast primtal");
            ulong number = Convert.ToUInt64(Console.ReadLine());

            Console.WriteLine(IsPrime(number));
            HashSet<ulong> factors = GetPrimeFactors(number);

            foreach (ulong factor in factors)
            {
                Console.Write($"{factor},");
            }
        }
        public static bool IsPrime(ulong number)
        {
            if (number <= 1)
            {
                return false;
            }
            for (ulong i = 2; i < number; i++)
            {

                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public static HashSet<ulong> GetPrimeFactors(ulong number)
        {
            HashSet<ulong> factorNumbers = new HashSet<ulong>();
            if (number <= 1)
            {
                return new HashSet<ulong>();
            }
            for (ulong i = 2; number > i; i++)
            {
                if (IsPrime(i))
                {

                    if (number % i == 0)
                    {
                        factorNumbers.Add(i);
                        
                    }

                }
            }
            return factorNumbers;
        }

    }
}

