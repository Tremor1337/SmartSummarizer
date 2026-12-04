using ques1;

public class Program
{
    public static void Main(string[] args)
    {
        
        DataAnalyser analyser = new DataAnalyser(new MinMaxSummary());


        Random random = new Random();
        List<int> numbers = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            int randomNumber = random.Next(1, 1000);  
            analyser.AddNumber(randomNumber);
            numbers.Add(randomNumber);
        }

        Console.WriteLine("Random numbers in the list: " + string.Join(", ", numbers));

        analyser.Summarise();

        int randNumber = random.Next(1, 1000);
        analyser.AddNumber(randNumber);
        numbers.Add(randNumber);
        randNumber = random.Next(1, 1000);
       
        analyser.AddNumber(randNumber);
        numbers.Add(randNumber);
        randNumber = random.Next(1, 1000);
        analyser.AddNumber(randNumber);
        numbers.Add(randNumber);
        Console.WriteLine("\nlist after adding three more numbers: " + string.Join(", ", numbers));

        // Switch strategy using switch
        switch (analyser.Strategy.GetType().Name)
        {
            case "MinMaxSummary":
                analyser.Strategy = new AverageSummary();
                break;
        }

        analyser.Summarise();  // AverageSummary
        
    }
}
