using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace BtreeGhoul
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int t = 3;
            BTree bTree = new BTree(t);

            int[] randomArray = GenerateRandomArray(10000, -100000, 100000);

            List<OperationMetrics> insertMetrics = new List<OperationMetrics>();
            foreach (int num in randomArray)
            {
                var stopwatch = Stopwatch.StartNew();
                int operations = bTree.Insert(num);
                stopwatch.Stop();
                insertMetrics.Add(new OperationMetrics
                {
                    Value = num,
                    TimeMs = stopwatch.ElapsedMilliseconds,
                    Operations = operations
                });
            }

            List<OperationMetrics> searchMetrics = new List<OperationMetrics>();
            Random rand = new Random();
            for (int i = 0; i < 100; i++)
            {
                int randomIndex = rand.Next(0, randomArray.Length);
                int target = randomArray[randomIndex];
                var stopwatch = Stopwatch.StartNew();
                int operations = bTree.Search(target);
                stopwatch.Stop();
                searchMetrics.Add(new OperationMetrics
                {
                    Value = target,
                    TimeMs = stopwatch.ElapsedMilliseconds,
                    Operations = operations
                });
            }

            List<OperationMetrics> deleteMetrics = new List<OperationMetrics>();
            for (int i = 0; i < 1000; i++)
            {
                int randomIndex = rand.Next(0, randomArray.Length);
                int target = randomArray[randomIndex];
                var stopwatch = Stopwatch.StartNew();
                int operations = bTree.Delete(target);
                stopwatch.Stop();
                deleteMetrics.Add(new OperationMetrics
                {
                    Value = target,
                    TimeMs = stopwatch.ElapsedMilliseconds,
                    Operations = operations
                });
            }

            // Сохранение данных и вычисление средних значений
            SaveMetrics("insert_metrics.csv", insertMetrics);
            SaveMetrics("search_metrics.csv", searchMetrics);
            SaveMetrics("delete_metrics.csv", deleteMetrics);

            double avgInsertTime = CalculateAverageTime(insertMetrics);
            double avgSearchTime = CalculateAverageTime(searchMetrics);
            double avgDeleteTime = CalculateAverageTime(deleteMetrics);

            double avgInsertOps = CalculateAverageOperations(insertMetrics);
            double avgSearchOps = CalculateAverageOperations(searchMetrics);
            double avgDeleteOps = CalculateAverageOperations(deleteMetrics);

            Console.WriteLine($"Среднее время вставки: {avgInsertTime:F6} мс, операций: {avgInsertOps:F2}");
            Console.WriteLine($"Среднее время поиска: {avgSearchTime:F6} мс, операций: {avgSearchOps:F2}");
            Console.WriteLine($"Среднее время удаления: {avgDeleteTime:F6} мс, операций: {avgDeleteOps:F2}");

        }

        static int[] GenerateRandomArray(int size, int minValue, int maxValue)
        {
            int[] array = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
            {


                array[i] = rand.Next(minValue, maxValue);
            }
            return array;
        }

        static void SaveMetrics(string filename, List<OperationMetrics> metrics)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine("Value,TimeMs,Operations");
                foreach (var metric in metrics)
                {
                    writer.WriteLine($"{metric.Value},{metric.TimeMs},{metric.Operations}");
                }
            }
        }

        static double CalculateAverageTime(List<OperationMetrics> metrics)
        {
            double total = 0;
            foreach (var metric in metrics)
            {
                total += metric.TimeMs;
            }
            return total / metrics.Count;
        }

        static double CalculateAverageOperations(List<OperationMetrics> metrics)
        {
            double total = 0;
            foreach (var metric in metrics)
            {
                total += metric.Operations;
            }
            return total / metrics.Count;
        }
    }
}
