using System;
using System.Diagnostics;
class Program
{
    public static void Main(string[] args)
    {
        double chois;
        bool menu = true;
        while (menu)
        {
            Console.WriteLine("Выберите действие: \n 1. Отгадай ответ\n 2. Об авторе \n 3. Сортировка массивов \n 4. Выход");
            chois = Number();
            switch (chois)
            {
                case 1:
                    FirstCase();
                    break;

                case 2:
                    SecondCase();
                    break;
                case 3:
                    ThirdCase();
                    break;
                case 4:
                    if (Exitdn())
                    {
                        menu=false;
                    }
                    break;
            }
        }
    }

    static double Number()
    {
        double num;
        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Ошибка.Введите число!");
            return 0;
        }
        return num;
    }

    static void Function(double a, double b, out double res)
    {
        const double pi = Math.PI;
        const double e = Math.E;
        double ugol = (pi / 2) + a;
        double v1 = Math.Pow(Math.Cos(pi), 7);
        double v2 = Math.Sqrt(Math.Log(Math.Pow(b, 4), e));
        double v3 = Math.Pow(Math.Sin(ugol), 2);
        if (v3 == 0)
        {
            Console.WriteLine("Ошибка. Введи другие значения, на 0 делить нельзя");
            res=double.NaN;
            return;
        }
        double chis = v1 + v2;
        res = chis / v3;
        Console.WriteLine("Результат:"+res);
    }

    static void Repeat(double res)
    {
        for (byte i = 3; i>0; i--)
        {
            Console.WriteLine("Осталось попыток:"+i);
            Console.Write("Введите предполагаемый ответ: ");
            double userResult = Number();
            if (Math.Round(res, 2)==Math.Round(userResult, 2))
            {
                Console.WriteLine("Вы угадали ответ!");
                break;
            }
            else
            {
                Console.WriteLine("Неправильный ответ!");
            }
        }
    }

    static void FirstCase()
    {
        Console.WriteLine("Вы выбрали действие 1");
        Console.Write("Введите число а:");
        double a = Number();
        Console.Write("Введите число б:");
        double b = Number();
        if (b <= 0)
        {
            Console.WriteLine("Ошибка. Вводи положительные значения");
            return;
        }
        Function(a, b, out double res);
        if (double.IsNaN(res))
        {
            return;
        }
        else
        {
            Repeat(res);
        }
    }

    static void SecondCase()
    {
        Console.WriteLine("Вы выбрали действие 2 \n ФИО автора: Сафиуллина Юлия Маратовна \n Группа: 6102-090301D \n");
    }
    static bool Exitdn()
    {
        Console.WriteLine("Выход из программы \n Вы уверены, что хотите выйти? Нажмите д, чтобы выйти \n Нажмите н, чтобы остаться");
        while (true)
        {
            string pusk = Console.ReadLine();
            if (pusk=="д")
            {
                Console.WriteLine("Выход из программы");
                return true;
            }
            else if (pusk=="н")
            {
                Console.WriteLine("Остаемся в программе");
                return false;
            }
            else
            {
                Console.WriteLine("Неверный ввод.Введите 'д' или 'н'.");
            }
        }
    }

    static int[] Randomizer(int n)
    {
        Random r = new Random();
        int[] arr = new int[n];
        for (int i = 0; i<n; i++)
        {
            arr[i]=r.Next(1, 101);
        }
        return arr;
    }

    static int LongArr()
    {
        Console.WriteLine("Введите количество элементов массива:");
        int n;
        

        while (!int.TryParse(Console.ReadLine(), out n) || n<=0)
        {
            Console.WriteLine("Размер массива должен быть целым числом больше 0");
            n=0;
        }
        return n;
    }

    static int[] CopyArr(int[] arr)
    {
        return (int[])arr.Clone();
    }

    static void WriteArr(string txt,int[] arr)
    {
        if (arr.Length<=10)
        {
            Console.WriteLine(txt + string.Join(", ", arr));
        }
    }

    static void Bubble(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i<n-1; i++)
        {
            for (int j = 0; j<n-1-i; j++)
            {
                if (arr[j]>arr[j+1])
                {
                    int t = arr[j];
                    arr[j]=arr[j+1];
                    arr[j+1]=t;
                }
            }
        }
    }

    static void Shell(int[] arr)
    {
        int n = arr.Length;
        for (int step = n/2; step>0; step/=2)
        {
            for (int i = step; i<n; i++)
            {
                int t = arr[i];
                int l;
                for (l=i; l>=step && arr[l-step]>t; l-=step)
                {
                    arr[l]=arr[l-step];
                }
                arr[l]=t;
            }
        }
    }

    static double Timer(Action<int[]> sort, int[] array)
    {
        Stopwatch sw = Stopwatch.StartNew();
        sort(array);
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;

    }

    static void ThirdCase()
    {
        int n = LongArr();
        if (n==0)
        {
            return;
        }
        int[] arr1 = Randomizer(n);
        double timeShell = Timer(Shell, CopyArr(arr1));
        double timeBubble = Timer(Bubble, CopyArr(arr1));
        int[] sortirovka =CopyArr(arr1);
        Shell(sortirovka);
        Console.WriteLine("Время сортировки методом Шелла:"+timeShell+" мс");
        Console.WriteLine("Время сортировки пузырьком:"+timeBubble+" мс");
        WriteArr("Изначальный массив:", arr1);
        WriteArr("Отсортированный массив:",sortirovka);
    }
}






