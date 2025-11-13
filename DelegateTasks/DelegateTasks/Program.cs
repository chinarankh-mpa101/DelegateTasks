using System.Reflection;

namespace DelegateTasks
{
    internal class Program
    {
        public delegate bool NumberFilter(int n);
        public delegate void Logger(string text);
        static void Main(string[] args)
        {


            Console.WriteLine("Hello, World!");
            int[] numbers = { -1, -2, 0, 1, 2, 3, 4, 5};
            List<int> evenNumbers = ApplyFilter(numbers, EvenNumbers);
            List <int> oddNumbers = ApplyFilter(numbers, OddNumbers);
            List<int> boyukdur0 = ApplyFilter(numbers, GreaterThanZero);
            List <int> negativeNumbers= ApplyFilter(numbers, NegativeNumbers);

            Console.WriteLine($"Cut ededler: {string.Join(", ", evenNumbers)}");
            Console.WriteLine($"Tek ededler: {string.Join(",", oddNumbers)}");
            Console.WriteLine($"0-dan boyuk ededler: {string.Join(",", boyukdur0)}");
            Console.WriteLine($"Menfi ededler:{string.Join(",", negativeNumbers)}");

            Logger consoleLogger = ConsoleName;
            Logger timeLogger = MessageWithTime;
            Logger upperLogger = UppercaseMessage;
            Logger fileLogger = ConsoleFile;




            LogMessage("Salam, bu test mesajıdır.", consoleLogger);
            LogMessage("Salam, bu test mesajıdır.", timeLogger);
            LogMessage("Salam, bu test mesajıdır.", upperLogger);
            LogMessage("Salam, bu test mesajıdır.", fileLogger);
        
        }


        public static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
        {
            List<int> result = new List<int>();
            foreach(var number in numbers)
            {
                if (filter(number))
                {
                    result.Add(number);
                }
            }
            return result;
        }

        public static bool EvenNumbers(int n)
        {
            return n % 2 == 0;
        }

        public static bool OddNumbers(int n)
        {
            return n % 2 == 1;
        }

        public static bool GreaterThanZero(int n)
        {
            return n > 0;
        }

        public static bool NegativeNumbers(int n)
        {
            return n < 0;
        }

        public static void LogMessage(string text, Logger logger)
        {
            logger(text);
        }
        public static void ConsoleName(string text)
        {
            Console.WriteLine($"Consola yazdigimiz ad: {text}");
        }

        public static void MessageWithTime(string text)
        {
            Console.WriteLine($"Console-a mesaj cixir zaman ile: {DateTime.Now} {text}");
        }

        public static void UppercaseMessage(string text)
        {
            Console.WriteLine($"Mesaji boyuk herflerle cixaran: {text.ToUpper()}");
        }

        public static void ConsoleFile(string text)
        {
            Console.WriteLine($"File console-a yazildi: {text}");

        }


    }
}
