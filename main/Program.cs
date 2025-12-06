using System;
using System.Diagnostics;

namespace SortingAlgorithmsLab
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №71\n");

            Console.Write("введи числа через пробел - ");
            string input = Console.ReadLine() ?? "";

            int[] source = Array.ConvertAll(input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);

            Console.WriteLine($"\nполучили массив [{string.Join(" ", source)}]\n");

            int[] arr1 = (int[])source.Clone();
            int[] arr2 = (int[])source.Clone();
            int[] arr3 = (int[])source.Clone();

            var stopwatch = new Stopwatch();

            int[] bubble = (int[])arr1.Clone();
            BubbleSort(bubble);
            Console.WriteLine($"Bubble Sort Result:     {string.Join(" ", bubble)}");

            int[] insertion = (int[])arr2.Clone();
            InsertionSort(insertion);
            Console.WriteLine($"Insertion Sort Result:  {string.Join(" ", insertion)}");

            int[] selection = (int[])arr3.Clone();
            SelectionSort(selection);
            Console.WriteLine($"Selection Sort Result:  {string.Join(" ", selection)}");

            Console.WriteLine("\nсортировка завершена");
            Console.ReadKey();
        }

        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        Swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIdx])
                        minIdx = j;
                }
                if (minIdx != i)
                    Swap(ref arr[i], ref arr[minIdx]);
            }
        }

        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    }
}

//-----------------------------------------------------------------------------------------------------

//Чем пузырьковая сортировка отличается от сортировки вставками?

//    Пузырьковая многократно сравнивает и меняет соседние элементы.
//    Сортировка вставками строит отсортированный префикс массива, 
//    сдвигая элементы вправо и вставляя текущий на нужное место.

//Какова временная сложность каждого алгоритма?

//    Все три алгоритма имеют сложность O(n²) в худшем и среднем случае. 
//    Insertion Sort в лучшем случае (почти отсортированный массив) — O(n).

//Какой алгоритм наиболее эффективен на почти отсортированных данных?

//    Сортировка вставками — адаптивный алгоритм, работает за линейное
//    время на почти отсортированных массивах.

//Что такое обмен элементов?

//    Операция замены местами двух элементов массива.

//Что такое стабильность сортировки?

//    Свойство сохранять относительный порядок равных элементов. Insertion 
//    Sort — стабильна, Bubble Sort и Selection Sort — нестабильны.

//пузырьковая сортировка(Bubble Sort);
//сортировка вставками(Insertion Sort);
//сортировка выбором(Selection Sort).

//Insertion Sort - демонстрирует наилучшую производительность на отсортированных и небольших
//массивах благодаря адаптивности.
//массивах благодаря адаптивности.
//Bubble Sort - с оптимизацией по флагу обмена, делает больше всего обменов.
//Selection Sort - выполняет минимальное количество обменов не более n–1