using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication33
{
    class Program
    {
        // Ввод числа с проверкой (универсальный метод)
        static double ReadDouble(string text)
        {
            double x;
            Console.Write(text);
            bool ok = double.TryParse(Console.ReadLine(), out x);
            while (!ok)
            {
                Console.WriteLine("Ошибка, введены буквы");
                Console.Write(text);
                ok = double.TryParse(Console.ReadLine(), out x);
            }
            return x;
        }

        // Вычисление функции
        static double CalcFunction(double a, double b)
        {
            double result = Math.Pow(Math.Log(b), 2) / (Math.Cos(a) - 1);
            return result;
        }

        // Игра "угадайка": на вход правильный ответ
        static void GuessGame(double result)
        {
            int att = 3;
            bool win = false;
            while (att > 0 && !win)
            {
                double answer = ReadDouble("Ответ: ");
                att--;
                if (Math.Round(answer, 2) == Math.Round(result, 2))
                {
                    win = true;
                    Console.WriteLine("Верно");
                }
                else
                {
                    Console.WriteLine("Неверно, осталость " + att + " попыток");
                }
            }
            if (!win)
            {
                Console.WriteLine("Вы проиграли, ответ: " + result.ToString("F2"));
            }
        }

        // Пункт 1. Отгадай ответ
        static void Game()
        {
            double a = ReadDouble("Введите a, (a != 0) : ");
            while (Math.Cos(a) - 1 == 0)
            {
                Console.WriteLine("Ошибка, на 0 делить нельзя");
                a = ReadDouble("Введите a, (a != 0) : ");
            }
            double b = ReadDouble("Введите b, (b > 0) : ");
            while (b < 0)
            {
                Console.WriteLine("Ошибка, лог определен при b > 0");
                b = ReadDouble("Введите b, (b > 0) : ");
            }
            double result = CalcFunction(a, b);
            GuessGame(result);
        }

        // Пункт 2. Об авторе
        static void About()
        {
            Console.WriteLine("\nАндросов Александр Геннадьевич\n 6105-090301D");
        }

        // Ввод длины массива (длина > 0)
        static int InputLength()
        {
            int LenArr;
            Console.Write("Введите размер массива n, (n > 0) : ");
            bool okN = int.TryParse(Console.ReadLine(), out LenArr);
            while (!okN || LenArr <= 0)
            {
                if (!okN)
                {
                    Console.WriteLine("Ошибка, введено не целое число");
                }
                else
                {
                    Console.WriteLine("Ошибка, размер должен быть больше 0");
                }
                Console.Write("Введите размер массива n, (n > 0) : ");
                okN = int.TryParse(Console.ReadLine(), out LenArr);
            }
            return LenArr;
        }

        // Создание массива и заполнение случайными числами
        static int[] CreateArray(int LenArr)
        {
            int[] Arr = new int[LenArr];
            Random Random = new Random();
            for (int i = 0; i < LenArr; i++)
            {
                Arr[i] = Random.Next(1, 100);
            }
            return Arr;
        }

        // Копия массива
        static int[] CopyArray(int[] Arr)
        {
            int[] copy = new int[Arr.Length];
            for (int i = 0; i < Arr.Length; i++)
            {
                copy[i] = Arr[i];
            }
            return copy;
        }

        // Вывод массива на экран
        static void PrintArray(int[] Arr)
        {
            if (Arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    Console.Write(Arr[i] + " ");
                }
                Console.WriteLine();
            }
        }

        // Сортировка пузырьком
        static int[] BubbleSort(int[] Arr)
        {
            for (int i = 0; i < Arr.Length - 1; i++)
            {
                for (int j = 0; j < Arr.Length - 1 - i; j++)
                {
                    if (Arr[j] > Arr[j + 1])
                    {
                        int temp = Arr[j];
                        Arr[j] = Arr[j + 1];
                        Arr[j + 1] = temp;
                    }
                }
            }
            return Arr;
        }

        // Сортировка перемешиванием
        static int[] ShakerSort(int[] Arr)
        {
            int left = 0;
            int right = Arr.Length - 1;
            while (left < right)
            {
                for (int i = left; i < right; i++)
                {
                    if (Arr[i] > Arr[i + 1])
                    {
                        int temp = Arr[i];
                        Arr[i] = Arr[i + 1];
                        Arr[i + 1] = temp;
                    }
                }
                right--;
                for (int i = right; i > left; i--)
                {
                    if (Arr[i - 1] > Arr[i])
                    {
                        int temp = Arr[i];
                        Arr[i] = Arr[i - 1];
                        Arr[i - 1] = temp;
                    }
                }
                left++;
            }
            return Arr;
        }

        // Пункт 3. Сортировка массива
        static void SortArrays()
        {
            int LenArr = InputLength();
            int[] Arr = CreateArray(LenArr);
            int[] Arr1 = CopyArray(Arr);
            int[] Arr2 = CopyArray(Arr);

            Console.WriteLine("Массив до сортировки:");
            PrintArray(Arr);

            Stopwatch Timer = new Stopwatch();

            Timer.Start();
            Arr1 = BubbleSort(Arr1);
            Timer.Stop();
            double Time1 = Timer.Elapsed.TotalMilliseconds;

            Timer.Reset();
            Timer.Start();
            Arr2 = ShakerSort(Arr2);
            Timer.Stop();
            double Time2 = Timer.Elapsed.TotalMilliseconds;

            Console.WriteLine("Массив после сортировки пузырьком:");
            PrintArray(Arr1);
            Console.WriteLine("Массив после сортировки перемешиванием:");
            PrintArray(Arr2);

            Console.WriteLine("Время сортировки пузырьком: " + Time1 + " мс");
            Console.WriteLine("Время сортировки перемешиванием: " + Time2 + " мс");
            if (Time1 < Time2)
            {
                Console.WriteLine("Пузырьком быстрее");
            }
            else if (Time2 < Time1)
            {
                Console.WriteLine("Перемешиванием быстрее");
            }
            else
            {
                Console.WriteLine("Время одинаковое");
            }
        }

        // Пункт 4. Выход (true - закрыть программу, false - остаться)
        static bool Exit()
        {
            bool Exit = false;
            bool ask = true;
            while (ask)
            {
                Console.Write("Вы уверены, что хотите выйти?\nд) Выйти  н) Остаться\nВаш ответ: ");
                char ans;
                bool okAns = char.TryParse(Console.ReadLine(), out ans);
                while (!okAns)
                {
                    Console.WriteLine("Ошибка");
                    Console.Write("Вы уверены, что хотите выйти?\nд) Выйти  н) Остаться\nВаш ответ: ");
                    okAns = char.TryParse(Console.ReadLine(), out ans);
                }
                if (ans == 'д')
                {
                    Exit = true;
                    ask = false;
                }
                else if (ans == 'н')
                {
                    ask = false;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите д или н");
                }
            }
            return Exit;
        }

        static void Main(string[] args)
        {
            bool work = true;
            while (work)
            {
                Console.WriteLine("\nГлавное меню\n1) Отгадай ответ\n2) Об авторе\n3) Сортировка массива\n4) Выход\n");
                Console.Write("Выберите пунк: ");
                string choise = Console.ReadLine();
                switch (choise)
                {
                    case "1":
                        Game();
                        break;
                    case "2":
                        About();
                        break;
                    case "3":
                        SortArrays();
                        break;
                    case "4":
                        if (Exit())
                        {
                            work = false;
                        }
                        break;
                }
            }
        }
    }
}
