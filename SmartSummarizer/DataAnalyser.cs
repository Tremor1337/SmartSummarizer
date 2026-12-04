using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ques1
{
    public class DataAnalyser
    {
        private List<int> _numbers;
        private SummaryStrategy _strategy;

        
        public DataAnalyser(SummaryStrategy strategy)
        {
            _numbers = new List<int>();
            _strategy = strategy;
        }

        
        public DataAnalyser()
        {
            _numbers = new List<int>();
            _strategy = new AverageSummary();
        }


        public void AddNumber(int num) => _numbers.Add(num);


        public void Summarise() => Strategy.PrintSummary(_numbers);


        public SummaryStrategy Strategy
        {
            get { return _strategy; }
            set { _strategy = value; }
        }
    }

}
