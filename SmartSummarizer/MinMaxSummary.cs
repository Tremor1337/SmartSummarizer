using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ques1
{
    public class MinMaxSummary : SummaryStrategy
    {
        public override void PrintSummary(List<int> numbers)
        {
            int min = numbers[0];
            int max = numbers[0];
            int i = 0;

            while (i < numbers.Count)
            {
                if (numbers[i] < min) min = numbers[i];
                if (numbers[i] > max) max = numbers[i];
                i++;
            }

            Console.WriteLine($"Min: {min}, Max: {max}");
        }
    }
}
