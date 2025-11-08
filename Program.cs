using System;
using System.Diagnostics;

class Program
{
    // Меню Мб главное
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== Меню выбора ===");
            Console.WriteLine("1 - Отгадай ответ");
            Console.WriteLine("2 - Об авторе");
            Console.WriteLine("3 - Сортировка массива");
            Console.WriteLine("4 - Сапёр");
            Console.WriteLine("5 - Выход");
            Console.Write("Выберите пункт (1-5): ");

            int menu = Check_Int(1, 5);

            switch (menu)
            {
                case 1:
                    PlayGame();
                    break;
                case 2:
                    Author();
                    break;
                case 3:
                    SortArrays();
                    break;
                case 4:
                    Minesweeper();
                    break;
                case 5:
                    bool exactly = true;
                    while (exactly)
                    {
                        Console.WriteLine("Вы точно хотите выйти?");
                        Console.Write("д - да, н - нет: ");
                        string ext = Console.ReadLine();
                        if (ext == "д" || ext == "l")
                        {
                            exactly = false;
                            exit = true;
                        }
                        else if (ext == "н" || ext == "y")
                        {
                            exactly = false;
                        }
                        else
                        {
                            Console.WriteLine("Вы ввели неправильное значение!");
                        }
                    }
                    break;
            }
        }
    }

    // Начало игры угадайки
    static void PlayGame()
    {
        Console.Clear();
        Console.WriteLine("=== Игра: Отгадай ответ ===");
        int a = Check_Int("Введите число для a: ");

        double result = Task(a);
        Console.WriteLine("Попробуйте угадать число (округление до 2 знаков).");

        bool isGuessed = GuessNumber(result);
        if (isGuessed)
            Console.WriteLine("✅ Вы отгадали число!");
        else
            Console.WriteLine($"❌ Вы не отгадали. Правильный ответ: {result}");

        Console.WriteLine("\nНажмите любую клавишу...");
        Console.ReadKey();
    }

    static double Task(int a)
    {
        const double E = Math.E;
        double sinA = Math.Sin(a * Math.PI / 180);
        double tgA = Math.Tan(a * 2 * Math.PI / 180);
        double logE = Math.Log(Math.Pow(E, 2), 3);
        return Math.Round((sinA + tgA) / Math.Sqrt(logE), 2);
    }

    static bool GuessNumber(double correctAnswer)
    {
        for (int i = 3; i > 0; i--)
        {
            Console.Write($"Введите ваш ответ ({i} попытки): ");
            if (Сheck_Double() == correctAnswer)
                return true;
            Console.WriteLine("Неверно!");
        }
        return false;
    }
    // Конец игры угадайки

    // Об авторе
    static void Author()
    {
        Console.Clear();
        Console.WriteLine("------ Автор ------");
        Console.WriteLine("Бояков Алексей Юрьевич");
        Console.WriteLine("6101-090301D");
        Console.WriteLine("-------------------");
        Console.WriteLine("Нажмите клавишу...");
        Console.ReadKey();
    }
    // В С Ё


    // Начало сортировки
    static void SortArrays()
    {
        Console.Clear();
        Console.WriteLine("=== Сортировка массива ===");

        int n = Check_Array();

        int[] original = RandomArray(n);
        int[] arrBubble = CloneArray(original);
        int[] arrSelection = CloneArray(original);

        Console.WriteLine("\nИсходный массив:");
        PrintArray(original);

        Stopwatch swB = Stopwatch.StartNew();
        BubbleSort(arrBubble);
        swB.Stop();

        Stopwatch swS = Stopwatch.StartNew();
        SelectionSort(arrSelection);
        swS.Stop();

        Console.WriteLine($"\n1) Пузырьком — {swB.ElapsedMilliseconds} ms");
        PrintArray(arrBubble);

        Console.WriteLine($"\n2) Выбором — {swS.ElapsedMilliseconds} ms");
        PrintArray(arrSelection);

        Console.WriteLine("\nНажмите клавишу...");
        Console.ReadKey();
    }

    static int[] RandomArray(int len)
    {
        Random rnd = new Random();
        int[] arr = new int[len];
        for (int i = 0; i < len; i++) arr[i] = rnd.Next(0, 100);
        return arr;
    }

    static int[] CloneArray(int[] source)
    {
        int[] copy = new int[source.Length];
        for (int i = 0; i < source.Length; i++)
            copy[i] = source[i];
        return copy;
    }

    static void PrintArray(int[] arr)
    {
        if (arr.Length > 10)
            Console.WriteLine("[Слишком длинный]");
        else
            Console.WriteLine("[ " + string.Join(", ", arr) + " ]");
    }

    static int[] BubbleSort(int[] array)
    {
        int[] arr = CloneArray(array);
        for (int i = 0; i < arr.Length - 1; i++)
            for (int j = 0; j < arr.Length - i - 1; j++)
                if (arr[j] > arr[j + 1])
                    Swap(arr, j, j + 1);
        return arr;
    }

    static int[] SelectionSort(int[] array)
    {
        int[] arr = CloneArray(array);
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < arr.Length; j++)
                if (arr[j] < arr[min]) min = j;
            Swap(arr, i, min);
        }
        return arr;
    }

    static void Swap(int[] arr, int i, int j)
    {
        int t = arr[i];
        arr[i] = arr[j];
        arr[j] = t;
    }
    // Конец сортировки


    // Начало игры сапёр
    const int Mine = 5;
    const int Rows = 5;
    const int Columns = 5;

    static bool[,] mines;
    static bool[,] revealed;
    static bool[,] flagget;
    static void Minesweeper()
    {
        Console.Clear();
        Console.WriteLine("Вы выбрали игру сапер, для победы откройте все ячейки, не попадя в мину! Удачи!");
        Console.ReadLine();

        bool exit = false;
        while (!exit)
        {

            StartGame();
            PlayMinesweeper();

            Console.WriteLine("Сыграть еще раз?");
            string leave = Console.ReadLine().ToLower();
            if (leave == "н" || leave == "y")
                exit = true;
        }
    }

    static void StartGame()
    {
        mines = new bool[Rows, Columns];
        revealed = new bool[Rows, Columns];
        flagget = new bool[Rows, Columns];

        Random rnd = new Random();
        int placed = 0;
        while (placed < Mine)
        {
            int r = rnd.Next(Rows); int g = rnd.Next(Columns);
            if (!mines[r, g])
            {
                mines[r, g] = true;
                placed++;
            }
        }
    }

    static void PlayMinesweeper()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            DrawBoard(false);
            if (CheckWin())
            {
                Console.WriteLine("Вы победили, гооооол!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Введите следующий ход");
            string movement = Console.ReadLine().Replace(" ", "").ToUpper();

            bool flag = movement.StartsWith("F");
            if (flag)
            {
                movement = movement.Substring(1);
            }

            if (!ParseCoord(movement, out int r, out int c))
            {
                Console.WriteLine("Неверный ввод");
                Console.ReadKey();
                continue;
            }

            if (flag)
            {
                flagget[r, c] = !flagget[r, c];
                continue;
            }

            if (mines[r, c])
            {
                Console.Clear();
                RevealMines();
                DrawBoard(true);

                Console.WriteLine("Взрыв! Вы проиграли!");
                Console.ReadKey();
                return;
            }
            else
            {
                RevealEmpty(r, c);
            }
        }
    }

    static void DrawBoard(bool showMines)
    {
        Console.Write("   ");
        for (int i = 0; i < Columns; i++)
        {
            Console.Write($"{(char)('A' + i)} ");
        }
        Console.WriteLine();
        Console.Write("  ------------\n");


        for (int i = 0; i < Rows; i++)
        {
            Console.Write($"{i + 1} ");
            Console.Write('|');
            for (int j = 0; j < Columns; j++)
            {
                if (showMines && mines[i, j])
                    Console.Write("* ");
                else if (flagget[i, j])
                    Console.Write("F ");
                else if (revealed[i, j])
                {
                    int cnt = CountMines(i, j);
                    Console.Write(cnt == 0 ? "  " : cnt + " ");
                }
                else
                    Console.Write("# ");
            }
            Console.Write('|');
            Console.WriteLine();
        }
        Console.WriteLine("  ------------");
    }

    static int CountMines(int i, int j)
    {
        int count = 0;
        for (int k = -1; k <= 1; k++)
            for (int l = -1; l <= 1; l++)
            {
                if (k == 0 && l == 0) continue;
                int kn = k + i, ln = l + j;
                if (kn >= 0 && kn < Rows && ln >= 0 && ln < Columns)
                {
                    if (mines[kn, ln])
                        count++;
                }
            }
        return count;
    }

    static bool ParseCoord(string movement, out int r, out int c)
    {
        r = c = -1;
        if (movement.Length < 2)
            return false;
        char ch = movement[0];
        if (ch < 'A' || ch > 'E')
            return false;
        c = ch - 'A';
        if (!int.TryParse(movement.Substring(1), out r))
            return false;
        if (r < 1 || r > 5)
            return false;
        r--;
        return true;
    }

    static bool CheckWin()
    {
        int open = 0;
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (revealed[i, j] && !mines[i, j])
                    open++;
            }
        }
        return open == Rows * Columns - Mine;
    }

    static void RevealMines()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (mines[i, j])
                    revealed[i, j] = true;
            }
        }
    }

    static void RevealEmpty(int r, int c)
    {
        if (r < 0 || r >= Rows || c < 0 || c >= Columns) return;
        if (revealed[r, c] || mines[r, c]) return;

        revealed[r, c] = true;

        if (CountMines(r, c) == 0)
        {
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    if (i != 0 || j != 0)
                        RevealEmpty(r + i, c + j);
        }
    }
    //Конец игры В. С. Ё

    // Проверки на Правильность ввода (Валидность)
    static int Check_Int(string msg)
    {
        int x;
        Console.Write(msg);
        while (!int.TryParse(Console.ReadLine(), out x))
            Console.Write("Ошибка! Введите целое число: ");
        return x;
    }

    static int Check_Int(int min, int max)
    {
        while (true)
        {
            if (!int.TryParse(Console.ReadLine(), out int x) || x < min || x > max)
            {
                Console.Write($"Введите число от {min} до {max}: ");
                continue;
            }
            return x;
        }
    }

    static double Сheck_Double()
    {
        double x;
        while (!double.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Ошибка! Введите число: ");
        }
        return x;
    }

    static int Check_Array()
    {
        int n;
        Console.Write("Введите длину массива (>0): ");
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            Console.Write("Ошибка. Введите положительное: ");
        return n;
    }
}
