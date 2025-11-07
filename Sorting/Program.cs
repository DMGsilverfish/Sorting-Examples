using System;
using System.Collections.Generic;

namespace SortingComparison
{
    // Strategy interface for sorting algorithms
    public interface ISortStrategy
    {
        void Sort(List<int> numbers);
    }

    // Bubble Sort Implementation
    public class BubbleSort : ISortStrategy
    {
        public void Sort(List<int> numbers)
        {
            for (int i = 0; i < numbers.Count - 1; i++)
            {
                for (int j = 0; j < numbers.Count - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }
        }
    }

    // Merge Sort Implementation
    public class MergeSort : ISortStrategy
    {
        public void Sort(List<int> numbers)
        {
            var sorted = MergeSortList(numbers);
            numbers.Clear();
            numbers.AddRange(sorted);
        }

        private List<int> MergeSortList(List<int> numbers)
        {
            if (numbers.Count <= 1) return numbers;

            int middle = numbers.Count / 2;
            var left = numbers.GetRange(0, middle);
            var right = numbers.GetRange(middle, numbers.Count - middle);

            left = MergeSortList(left);
            right = MergeSortList(right);

            return Merge(left, right);
        }

        private List<int> Merge(List<int> left, List<int> right)
        {
            List<int> result = new List<int>();
            while (left.Count > 0 && right.Count > 0)
            {
                if (left[0] <= right[0])
                {
                    result.Add(left[0]);
                    left.RemoveAt(0);
                }
                else
                {
                    result.Add(right[0]);
                    right.RemoveAt(0);
                }
            }
            result.AddRange(left);
            result.AddRange(right);
            return result;
        }
    }

    // Quick Sort Implementation
    public class QuickSort : ISortStrategy
    {
        public void Sort(List<int> numbers)
        {
            QuickSortRecursive(numbers, 0, numbers.Count - 1);
        }

        private void QuickSortRecursive(List<int> numbers, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(numbers, low, high);
                QuickSortRecursive(numbers, low, pivotIndex - 1);
                QuickSortRecursive(numbers, pivotIndex + 1, high);
            }
        }

        private int Partition(List<int> numbers, int low, int high)
        {
            int pivot = numbers[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (numbers[j] < pivot)
                {
                    i++;
                    (numbers[i], numbers[j]) = (numbers[j], numbers[i]);
                }
            }
            (numbers[i + 1], numbers[high]) = (numbers[high], numbers[i + 1]);
            return i + 1;
        }
    }

    // Context class
    public class SortContext
    {
        private ISortStrategy _sortStrategy;

        public void SetSortStrategy(ISortStrategy sortStrategy)
        {
            _sortStrategy = sortStrategy;
        }

        public void ExecuteSort(List<int> numbers)
        {
            _sortStrategy.Sort(numbers);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 34, 12, 9, 56, 29, 88, 1, 45 };
            SortContext context = new SortContext();

            Console.WriteLine("Choose a sorting algorithm:");
            Console.WriteLine("1. Bubble Sort");
            Console.WriteLine("2. Merge Sort");
            Console.WriteLine("3. Quick Sort");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    context.SetSortStrategy(new BubbleSort());
                    Console.WriteLine("\nUsing Bubble Sort...");
                    break;
                case "2":
                    context.SetSortStrategy(new MergeSort());
                    Console.WriteLine("\nUsing Merge Sort...");
                    break;
                case "3":
                    context.SetSortStrategy(new QuickSort());
                    Console.WriteLine("\nUsing Quick Sort...");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Defaulting to Bubble Sort.");
                    context.SetSortStrategy(new BubbleSort());
                    break;
            }

            Console.WriteLine("Before Sorting: " + string.Join(", ", numbers));
            context.ExecuteSort(numbers);
            Console.WriteLine("After Sorting:  " + string.Join(", ", numbers));

            Console.ReadKey();
        }
    }
}
