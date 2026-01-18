using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace University.Assignments
{
    class AssignmentApp
    {
        static async Task GenerateRandomSequenceAsync()
        {
            await Task.Run(() =>
            {
                Random rng = new Random();
                List<int> sequence = new List<int>();
                
                Console.Write("Exercise A - ");
                int count = 0;
                while (count < 20)
                {
                    sequence.Add(rng.Next(0, 100));
                    Console.Write($"{sequence[count]} ");
                    count++;
                }
                Console.WriteLine();
            });
        }
        
        static async Task<List<int>> ExtractEvensAsync(List<int> inputList)
        {
            await Task.Delay(1500);
            List<int> resultSet = new List<int>();
            
            foreach(var num in inputList)
            {
                if (num % 2 == 0) resultSet.Add(num);
            }
            
            Console.Write("Exercise B - ");
            foreach (int val in resultSet)
            {
                Console.Write($"{val} ");
            }
            Console.WriteLine();
            return resultSet;
        }
        
        static async Task<List<int>> ExtractOddsAsync(List<int> inputList)
        {
            await Task.Delay(1500);
            List<int> resultSet = inputList.Where(n => n % 2 != 0).ToList();
            
            Console.Write("Exercise C - ");
            resultSet.ForEach(n => Console.Write($"{n} "));
            Console.WriteLine();
            return resultSet;
        }


        static async Task<int> ComputeTotalAsync(List<int> data)
        {
            await Task.Delay(1000);
            int total = data.Sum();
            Console.WriteLine($"Exercise D - {total}");
            return total;
        }
        
        
        static async Task Main(string[] args)
        {
            Console.WriteLine("Assignment App Launching...");
            List<int> initialData = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            Task firstJob = GenerateRandomSequenceAsync();
            await firstJob;
             
            var evenNumbers = await ExtractEvensAsync(initialData);
             
            var oddNumbers = await ExtractOddsAsync(initialData);
             
            int finalSum = await ComputeTotalAsync(initialData);

            Console.WriteLine("Assignment App Finished.");
        }
    }
}