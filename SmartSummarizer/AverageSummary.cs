using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ques1
{
    public class AverageSummary : SummaryStrategy
    {
        public override void PrintSummary(List<int> numbers)
        {
            int sum = 0;
            int i = 0;

            while (i < numbers.Count)
            {
                sum += numbers[i];
                i++;
            }

            float average = (float)sum / numbers.Count;
            Console.WriteLine($"Average: {average}");
        }
    }

}
