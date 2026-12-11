using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Olympics_exersize
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split();
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);

            int count = 0;
            int previous = -1;

            int maxDifference = 0;
            int first = 0;
            int second = 0;
            for (int i = a; i <= b; i++)
            {
                int number = 1;
                int sum = 0;
                while (number > 0)
                {
                    sum += number % 10;
                    number /= 10;
                    if (i % sum == 0)
                    {
                        count++;
                        if (previous != -1)
                        {
                          int difference = i - previous;
                          if (difference > maxDifference)
                            {
                                maxDifference = difference;
                                first = previous;
                                second = i;
                            }
                          
                        }
                        previous = i;
                    }
                }

            }

        }
    }
}
