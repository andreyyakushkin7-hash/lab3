using System;

namespace LaboratoryWork4
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n================ ГЛАВНОЕ МЕНЮ ================");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Игра: Крестики-нолики");
                Console.WriteLine("3. Об авторе");
                Console.WriteLine("4. Выход");
                Console.WriteLine("==============================================");
                Console.Write("Выберите пункт меню (1-4): ");

                string? menuChoice = Console.ReadLine();

                switch (menuChoice)
                {
                    case "1":
                        PlayGuessGameMenu();
                        break;

                    case "2":
                        PlayTicTacToeMenu();
                        break;

                    case "3":
                        ShowAuthorInfo();
                        break;

                    case "4":
                        if (ConfirmExit())
                        {
                            isRunning = false;
                        }
                        break;

                    default:
                        Console.WriteLine("Ошибка: Пункта с таким номером не существует. Выберите 1, 2, 3 или 4.");
                        break;
                }
            }

            Console.WriteLine("\nПрограмма завершена. До свидания!");
        }

        static double ReadDouble(string message)
        {
            double result = 0;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out result))
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода: Вы ввели некорректные символы вместо числа. Повторите ввод.");
                }
            }

            return result;
        }

        static int ReadInteger(string message)
        {
            int result = 0;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out result))
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода: Вы ввели некорректные символы вместо целого числа. Повторите ввод.");
                }
            }

            return result;
        }

        // ==================== 1. ОТГАДАЙ ОТВЕТ ====================

        static double CalculateFunction(double a, double b)
        {
            return (Math.Sqrt(a) + 5) / b;
        }

        static void ExecuteGuessing(double roundedResult)
        {
            int attemptsLeft = 3;
            bool isGuessed = false;

            while (attemptsLeft > 0 && !isGuessed)
            {
                Console.WriteLine($"\nУ вас осталось попыток: {attemptsLeft}");
                double userGuess = ReadDouble("Введите ваш предполагаемый ответ (округлите до 2 знаков): ");

                if (Math.Round(userGuess, 2) == roundedResult)
                {
                    Console.WriteLine("Поздравляем! Ответ верный. Вы выиграли!");
                    isGuessed = true;
                }
                else
                {
                    Console.WriteLine("Ответ неверный.");
                    attemptsLeft--;
                }
            }

            if (!isGuessed)
            {
                Console.WriteLine("\nВы проиграли! Превышено число попыток.");
                Console.WriteLine($"Правильный ответ (округленный): {roundedResult}");
            }
        }

        static void PlayGuessGameMenu()
        {
            Console.WriteLine("\n--- Игра: Отгадай ответ ---");
            Console.WriteLine("Математическая функция: f(a, b) = (sqrt(a) + 5) / b");

            double a = 0;
            bool isAValid = false;
            while (!isAValid)
            {
                a = ReadDouble("Введите вещественное число a (a >= 0): ");
                if (a >= 0)
                {
                    isAValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка ОДЗ: Корень из отрицательного числа брать нельзя!");
                }
            }

            double b = 0;
            bool isBValid = false;
            while (!isBValid)
            {
                b = ReadDouble("Введите вещественное число b (b != 0): ");
                if (b != 0)
                {
                    isBValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка ОДЗ: Деление на 0 невозможно!");
                }
            }

            double exactResult = CalculateFunction(a, b);
            double roundedResult = Math.Round(exactResult, 2);

            ExecuteGuessing(roundedResult);
        }

        // ==================== 2. КРЕСТИКИ-НОЛИКИ ====================

        static void PlayTicTacToeMenu()
        {
            Console.WriteLine("\n--- Игра: Крестики-нолики ---");
            char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            char currentPlayer = 'X';
            int movesCount = 0;
            bool isGameOver = false;

            while (!isGameOver)
            {
                PrintBoard(board);
                int cell = GetValidMove(board, currentPlayer);
                board[cell - 1] = currentPlayer;
                movesCount++;

                if (IsWinner(board, currentPlayer))
                {
                    PrintBoard(board);
                    Console.WriteLine($"\nПобеда! Игрок {currentPlayer} выиграл!");
                    isGameOver = true;
                }
                else if (IsDraw(movesCount))
                {
                    PrintBoard(board);
                    Console.WriteLine("\nНичья! Все клетки заполнены, победителя нет.");
                    isGameOver = true;
                }
                else
                {
                    currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                }
            }
        }

        static void PrintBoard(char[] board)
        {
            Console.WriteLine();
            Console.WriteLine($" {board} | {board} | {board} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {board} | {board} | {board} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {board} | {board} | {board} ");
            Console.WriteLine();
        }

        static int GetValidMove(char[] board, char player)
        {
            int move = 0;
            bool isValid = false;

            while (!isValid)
            {
                move = ReadInteger($"Ход игрока {player}. Выберите свободную клетку (1-9): ");

                if (move < 1 || move > 9)
                {
                    Console.WriteLine("Ошибка: Введите число от 1 до 9.");
                }
                else if (board[move - 1] == 'X' || board[move - 1] == 'O')
                {
                    Console.WriteLine("Ошибка: Эта клетка уже занята! Выберите другую.");
                }
                else
                {
                    isValid = true;
                }
            }

            return move;
        }

        static bool IsWinner(char[] b, char p)
        {
            return (b[0] == p && b[1] == p && b[2] == p) ||
                   (b[3] == p && b[4] == p && b[5] == p) ||
                   (b[6] == p && b[7] == p && b[8] == p) ||
                   (b[0] == p && b[3] == p && b[6] == p) ||
                   (b[1] == p && b[4] == p && b[7] == p) ||
                   (b[2] == p && b[5] == p && b[8] == p) ||
                   (b[0] == p && b[4] == p && b[8] == p) ||
                   (b[2] == p && b[4] == p && b[6] == p);
        }


        static bool IsDraw(int movesCount)
        {
            return movesCount >= 9;
        }

        // ==================== 3. ОБ АВТОРЕ И ВЫХОД ====================

        static void ShowAuthorInfo()
        {
            Console.WriteLine("\n--- Информация об авторе ---");
            Console.WriteLine("ФИО студента: Якушкин Андрей Милорадович");
            Console.WriteLine("Группа: 6104-090301D");
        }

        static bool ConfirmExit()
        {
            bool isConfirmationValid = false;
            bool shouldClose = false;

            while (!isConfirmationValid)
            {
                Console.Write("Вы действительно хотите выйти из программы? (д/н): ");
                string? confirmInput = Console.ReadLine()?.ToLower();

                if (confirmInput == "д")
                {
                    shouldClose = true;
                    isConfirmationValid = true;
                }
                else if (confirmInput == "н")
                {
                    shouldClose = false;
                    isConfirmationValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: Введено неверное значение. Требуется ввести 'д' или 'н'.");
                }
            }

            return shouldClose;
        }
    }
}
