using System.Diagnostics;

namespace Lab1_ComplexityTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arr1 = GenerateRandomArray(1000, 1, 1000);
            int[] arr2 = GenerateRandomArray(10000, 1, 1000);
            int[] arr3 = GenerateRandomArray(100000, 1, 1000);

            RunWithStopwatch(() => GetFirstNumber(arr1));
            Console.ReadLine();
            RunWithStopwatch(() => GetFirstNumber(arr2));
            Console.ReadLine();
            RunWithStopwatch(() => GetFirstNumber(arr3));
            Console.ReadLine();

            RunWithStopwatch(() => SumArray(arr1));
            Console.ReadLine();
            RunWithStopwatch(() => SumArray(arr2));
            Console.ReadLine();
            RunWithStopwatch(() => SumArray(arr3));
            Console.ReadLine();

            RunWithStopwatch(() => CheckEveryCombination(arr1));
            Console.ReadLine();
            RunWithStopwatch(() => CheckEveryCombination(arr2));
            Console.ReadLine();
            RunWithStopwatch(() => CheckEveryCombination(arr3));
            Console.ReadLine();

        }

        static void GetFirstNumber(int[] arr) => Console.WriteLine(arr[0]);

        static void SumArray(int[] arr)
        {

            int total = 0;

            foreach (int i in arr)
            {
                total += i;
            }

            Console.WriteLine($"The total of the array is {total}");

            return;
        }

        static void CheckEveryCombination(int[] arr)
        {

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length; j++)
                {
                    Console.WriteLine($"Comparing: {arr[i]} and {arr[j]}");
                }
            }
        }
        static int[] GenerateRandomArray(int length, int minValue, int maxValue)
        {
            Random rand = new Random();
            int[] array = new int[length];

            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(minValue, maxValue);
            }

            return array;
        }
        static void DisplayRuntime(Stopwatch stopwatch)
        {
            TimeSpan ts = stopwatch.Elapsed;

            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds,
                ts.Milliseconds / 10);
            Console.WriteLine("Time Taken: " + elapsedTime);
        }

        static void RunWithStopwatch(Action action)
        {
            Stopwatch sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            DisplayRuntime(sw);
        }

    }
}


