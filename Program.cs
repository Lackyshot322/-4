using System;
using System.Diagnostics;

namespace LabaNomer4
{
    class Program
    {
        private const string AuthorFullName = "Бакушкин Сергей Витальевич";
        private const string AuthorGroup = "6103-090301";

        // === Поля для игры «Сапёр» ===
        private const int MS_SIZE = 5;
        private const int MS_MINES = 5;
        private static readonly Random msRnd = new Random();
        private static bool[,] msMines;
        private static bool[,] msRevealed;
        private static int[,] msAdjacentCounts;
        private static bool msGameOver;
        private static bool msWin;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool exitProgram = false;
            while (!exitProgram)
            {
                PrintMainMenu();
                int choice = ReadInt("Выберите пункт меню: ", 1, 6);

                switch (choice)
                {
                    case 1:
                        PlayGuessingGame();
                        break;
                    case 2:
                        ShowAuthorInfo();
                        break;
                    case 3:
                        RunArraySorting();
                        break;
                    case 4:
                        PlayMinesweeper();
                        break;
                    case 5:
                        exitProgram = ConfirmExit();
                        break;
                }
            }
        }

        static void PrintMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("            ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("========================================");
            Console.WriteLine("  1. Отгадай ответ");
            Console.WriteLine("  2. Об авторе");
            Console.WriteLine("  3. Сортировка массива");
            Console.WriteLine("  4. Сапёр");
            Console.WriteLine("  5. Выход");
            Console.WriteLine("========================================");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    if (value >= min && value <= max)
                        return value;
                    Console.WriteLine($"Ошибка: число должно быть в диапазоне от {min} до {max}.");
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не число. Попробуйте снова.");
                }
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value))
                    return value;
                Console.WriteLine("Ошибка: введено не число. Попробуйте снова.");
            }
        }

       

        static void PlayGuessingGame()
        {
            Console.WriteLine();
            Console.WriteLine("=========== ИГРА «ОТГАДАЙ ОТВЕТ» ===========");
            Console.WriteLine("Функция: f(α) = (sin(α) + tg(2α)) / sqrt(ln(e^2) / ln(3))");
            Console.WriteLine("Область допустимых значений:");
            Console.WriteLine("  * α — любое число в градусах");
            Console.WriteLine("  * cos(2α) ≠ 0, т.е. α ≠ 45° + 90°·k");
            Console.WriteLine("============================================");

            double alphaRad;
            while (true)
            {
                double alphaDeg = ReadDouble("Введите значение α (в градусах): ");
                alphaRad = alphaDeg * Math.PI / 180.0;

                if (Math.Abs(Math.Cos(2 * alphaRad)) < 1e-12)
                {
                    Console.WriteLine("Ошибка: tg(2α) не определён (cos(2α) = 0). Введите другое α.");
                }
                else
                {
                    break;
                }
            }

            double correctAnswer = CalculateFunction(alphaRad);
            Console.WriteLine("Функция вычислена. У вас есть 3 попытки, чтобы отгадать ответ.");
            Console.WriteLine("Ответ сравнивается с точностью до 2 знаков после запятой.");

            GuessAnswer(correctAnswer);
            Console.WriteLine("Возврат в главное меню...");
        }

        static double CalculateFunction(double alphaRad)
        {
            double numerator = Math.Sin(alphaRad) + Math.Tan(2 * alphaRad);
            double eSquared = Math.E * Math.E;
            double denominator = Math.Sqrt(Math.Log(eSquared) / Math.Log(3.0));
            return numerator / denominator;
        }

        static void GuessAnswer(double correctAnswer)
        {
            int attemptsLeft = 3;
            bool guessed = false;

            while (attemptsLeft > 0 && !guessed)
            {
                double userAnswer = ReadDouble($"Попытка {4 - attemptsLeft}. Введите ваш ответ: ");

                double roundedUser = Math.Round(userAnswer, 2);
                double roundedCorrect = Math.Round(correctAnswer, 2);

                if (Math.Abs(roundedUser - roundedCorrect) < 1e-9)
                {
                    Console.WriteLine(">>> Поздравляем! Ответ верный. Вы выиграли! <<<");
                    guessed = true;
                }
                else
                {
                    attemptsLeft--;
                    Console.WriteLine("Ответ неверный.");
                    if (attemptsLeft > 0)
                        Console.WriteLine($"У вас осталось попыток: {attemptsLeft}");
                }
            }

            if (!guessed)
            {
                Console.WriteLine(">>> Вы проиграли. <<<");
                Console.WriteLine($"Правильный ответ: {Math.Round(correctAnswer, 2)}");
            }
        }

        // ==================== ОБ АВТОРЕ ====================

        static void ShowAuthorInfo()
        {
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Студент: " + AuthorFullName);
            Console.WriteLine("Группа : " + AuthorGroup);
            Console.WriteLine("----------------------------------------");
        }

        // ==================== СОРТИРОВКА МАССИВА ====================

        static void RunArraySorting()
        {
            Console.WriteLine();
            Console.WriteLine("=========== СОРТИРОВКА МАССИВА ===========");

            int n = ReadArrayLength();
            int[] original = CreateAndFillArray(n);
            int[] copyForBubble = CopyArray(original);
            int[] copyForShaker = CopyArray(original);
            Stopwatch sw1 = Stopwatch.StartNew();
            BubbleSort(copyForBubble);
            sw1.Stop();
            Stopwatch sw2 = Stopwatch.StartNew();
            ShakerSort(copyForShaker);
            sw2.Stop();

            Console.WriteLine();
            Console.WriteLine("--- Массив ДО сортировки ---");
            PrintArray(original);

            Console.WriteLine();
            Console.WriteLine("--- Массив ПОСЛЕ сортировки пузырьком ---");
            PrintArray(copyForBubble);

            Console.WriteLine();
            Console.WriteLine("--- Массив ПОСЛЕ сортировки перемешиванием ---");
            PrintArray(copyForShaker);

            Console.WriteLine();
            Console.WriteLine("--- Сравнение времени выполнения ---");
            Console.WriteLine($"Сортировка пузырьком     : {sw1.Elapsed.TotalMilliseconds:F3} мс");
            Console.WriteLine($"Сортировка перемешиванием: {sw2.Elapsed.TotalMilliseconds:F3} мс");

            if (sw1.Elapsed < sw2.Elapsed)
                Console.WriteLine("Быстрее: сортировка пузырьком.");
            else if (sw2.Elapsed < sw1.Elapsed)
                Console.WriteLine("Быстрее: сортировка перемешиванием.");
            else
                Console.WriteLine("Время выполнения одинаково (в пределах точности).");

            Console.WriteLine("Возврат в главное меню...");
        }

        static int ReadArrayLength()
        {
            while (true)
            {
                Console.Write("Введите длину массива n (> 0): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int n) && n > 0)
                    return n;
                Console.WriteLine("Ошибка: длина массива должна быть целым числом больше 0.");
            }
        }

        static int[] CreateAndFillArray(int n)
        {
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
                arr[i] = rnd.Next(-100, 101);
            return arr;
        }

        static int[] CopyArray(int[] source)
        {
            int[] copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }

            Console.Write("[ ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1) Console.Write(", ");
            }
            Console.WriteLine(" ]");
        }

        static int[] BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int tmp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tmp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
            return arr;
        }

        static int[] ShakerSort(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                bool swapped = false;

                for (int i = left; i < right; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int tmp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = tmp;
                        swapped = true;
                    }
                }
                right--;

                for (int i = right; i > left; i--)
                {
                    if (arr[i - 1] > arr[i])
                    {
                        int tmp = arr[i - 1];
                        arr[i - 1] = arr[i];
                        arr[i] = tmp;
                        swapped = true;
                    }
                }
                left++;

                if (!swapped) break;
            }
            return arr;
        }

        static void PlayMinesweeper()
        {
            Console.WriteLine();
            Console.WriteLine("=============== ИГРА «САПЁР» ===============");
            Console.WriteLine("Поле 5x5, спрятано 5 мин.");
            Console.WriteLine("Открывайте безопасные клетки. Формат ввода: B3.");
            Console.WriteLine("Символы: # — закрыто, . — пусто, 1..8 — мины рядом, * — мина.");
            Console.WriteLine("============================================");

            bool playAgain = true;
            while (playAgain)
            {
                StartNewMinesweeperGame();
                MinesweeperLoop();

                Console.Write("\nСыграть ещё раз? (д/н): ");
                string answer = Console.ReadLine();
                playAgain = (answer == "д" || answer == "Д");
                Console.WriteLine();
            }
            Console.WriteLine("Возврат в главное меню...");
        }

        static void StartNewMinesweeperGame() // СОЗДАНИЕ НОВОЙ КАТКИ ЗАПИСЬ КОЛИЧЕСТВА МИН
        {
            msMines = new bool[MS_SIZE, MS_SIZE];
            msRevealed = new bool[MS_SIZE, MS_SIZE];
            msAdjacentCounts = new int[MS_SIZE, MS_SIZE];
            msGameOver = false;
            msWin = false;

            int placed = 0;
            while (placed < MS_MINES)
            {
                int r = msRnd.Next(MS_SIZE);
                int c = msRnd.Next(MS_SIZE);
                if (!msMines[r, c])
                {
                    msMines[r, c] = true;
                    placed++;
                }
            }
            for (int r = 0; r < MS_SIZE; r++)
                for (int c = 0; c < MS_SIZE; c++)
                    msAdjacentCounts[r, c] = CountAdjacentMines(r, c);
        }

        static void MinesweeperLoop() // ОБРАБОТКА ВСЕГО
        {
            while (!msGameOver)
            {
                DrawMinesweeperBoard();

                int row, col;
                if (!TryReadMinesweeperCoords(out row, out col))
                {
                    Console.WriteLine("Некорректный ввод. Используйте формат A1..E5.");
                    continue;
                }

                if (msRevealed[row, col])
                {
                    Console.WriteLine("Эта клетка уже открыта. Выберите другую.");
                    continue;
                }

                if (msMines[row, col])
                {
                    msRevealed[row, col] = true;
                    msGameOver = true;
                    msWin = false;
                    DrawMinesweeperBoard();
                    Console.WriteLine("\n*** ВЫ НАТКНУЛИСЬ НА МИНУ! Игра проиграна. ***");
                    return;
                }

                msRevealed[row, col] = true;

                if (AllSafeMinesweeperCellsRevealed())
                {
                    msGameOver = true;
                    msWin = true;
                    DrawMinesweeperBoard();
                    Console.WriteLine("\n*** ПОБЕДА! Все безопасные клетки открыты! ***");
                }
            }
        }

        static bool AllSafeMinesweeperCellsRevealed() // ПРОВЕРКА ПОБЕДЫ
        {
            for (int r = 0; r < MS_SIZE; r++)
                for (int c = 0; c < MS_SIZE; c++)
                    if (!msMines[r, c] && !msRevealed[r, c])
                        return false;
            return true;
        }

        static int CountAdjacentMines(int row, int col) // ПРОВЕРКА НАЛИЧИЯ МИН ВОКРУГ КЛЕТКИ 
        {
            int count = 0;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nr = row + dr, nc = col + dc;
                    if (nr >= 0 && nr < MS_SIZE && nc >= 0 && nc < MS_SIZE && msMines[nr, nc])
                        count++;
                }
            return count;
        }

        static bool TryReadMinesweeperCoords(out int row, out int col) // ВВОД СЛЕДУЮЩЕГО ХОДА
        {
            row = col = -1;
            Console.Write("Введите координаты (например, B3): ");
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return false;

            input = input.Trim().ToUpper();
            if (input.Length != 2) return false;

            char letter = input[0];
            char digit = input[1];

            if (letter < 'A' || letter >= 'A' + MS_SIZE) return false;
            if (digit < '1' || digit >= '1' + MS_SIZE) return false;

            col = letter - 'A';
            row = digit - '1';
            return true;
        }

        static void DrawMinesweeperBoard() // ВЫВОД ТЕКУЩЕГО ПОЛЯ
        {
            Console.WriteLine();
            Console.Write("   ");
            for (int c = 0; c < MS_SIZE; c++)
                Console.Write($"{(char)('A' + c)} ");
            Console.WriteLine();

            for (int r = 0; r < MS_SIZE; r++)
            {
                Console.Write($"{r + 1}  ");
                for (int c = 0; c < MS_SIZE; c++)
                {
                    if (msRevealed[r, c])
                    {
                        if (msMines[r, c])
                            Console.Write("* ");
                        else
                        {
                            int n = msAdjacentCounts[r, c];
                            Console.Write(n == 0 ? ". " : $"{n} ");
                        }
                    }
                    else
                    {
                        Console.Write("# ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static bool ConfirmExit()
        {
            while (true)
            {
                Console.Write("Вы действительно хотите выйти? (д/н): ");
                string input = Console.ReadLine();

                if (input == "д" || input == "Д")
                {
                    Console.WriteLine("Программа завершена. До свидания!");
                    return true;
                }
                if (input == "н" || input == "Н")
                    return false;

                Console.WriteLine("Ошибка: введите 'д' или 'н'.");
            }
        }
    }
}